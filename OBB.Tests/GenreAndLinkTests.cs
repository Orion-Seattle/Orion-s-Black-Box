using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class GenreAndLinkTests : IDisposable
{
    private const int Horror = 6;

    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private int AddHorrorFilm()
    {
        using var db = _db.New();
        var film = Make.Film();
        db.AddRange(film, new ItemGenre { Item = film.Item, GenreId = Horror, Position = 1 });
        db.SaveChanges();
        return film.ItemId;
    }

    [Fact]
    public void Removed_genre_can_be_added_back()
    {
        var itemId = AddHorrorFilm();

        using (var db = _db.New())
        {
            db.Remove(db.ItemGenres.Single(g => g.ItemId == itemId));
            db.SaveChanges();
        }

        using (var db = _db.New())
        {
            Assert.Empty(db.ItemGenres);
            db.Add(new ItemGenre { ItemId = itemId, GenreId = Horror, Position = 1 });
            db.SaveChanges();
        }

        using var check = _db.New();
        Assert.Equal(Horror, Assert.Single(check.ItemGenres.Where(g => g.ItemId == itemId)).GenreId);
    }

    [Fact]
    public void Genre_in_use_cannot_be_deleted()
    {
        AddHorrorFilm();
        using (var db = _db.New())
        {
            db.Remove(db.Genres.Single(g => g.Id == Horror));
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        using var check = _db.New();
        Assert.Single(check.ItemGenres);
        Assert.True(check.Genres.Any(g => g.Id == Horror));
    }

    private (int FilmId, int BookId) AddLinkedFilmAndBook()
    {
        using var db = _db.New();
        // Вид вещи — это строка справочника: для связи ядру модуль книг не нужен.
        db.Add(new ItemKind { Key = "book", NameRu = "Книга", NameEn = "Book" });
        var film = Make.Film();
        var book = Make.Item("book", "Кто идёт?", "Who Goes There?", 1938);
        db.AddRange(film, book, new ItemLink
        {
            FromItem = film.Item, ToItem = book, Kind = "adaptation", Why = "Та же паранойя"
        });
        db.SaveChanges();
        return (film.ItemId, book.Id);
    }

    [Fact]
    public void Link_between_different_kinds_is_readable_from_both_sides()
    {
        var (filmId, bookId) = AddLinkedFilmAndBook();

        using var db = _db.New();
        var film = db.Items.Include(i => i.LinksFrom).ThenInclude(l => l.ToItem).Single(i => i.Id == filmId);
        var forward = Assert.Single(film.LinksFrom);
        Assert.Equal("book", forward.ToItem.Kind);
        Assert.Equal("Та же паранойя", forward.Why);

        using var other = _db.New();
        var book = other.Items.Include(i => i.LinksTo).ThenInclude(l => l.FromItem).Single(i => i.Id == bookId);
        var backward = Assert.Single(book.LinksTo);
        Assert.Equal(filmId, backward.FromItem.Id);
        Assert.Equal("film", backward.FromItem.Kind);
        Assert.Equal("Экранизировано", other.LinkKinds.Single(k => k.Key == backward.Kind).ReverseNameRu);
    }

    [Fact]
    public void Item_cannot_be_linked_to_itself()
    {
        var itemId = AddHorrorFilm();
        using var db = _db.New();
        db.Add(new ItemLink { FromItemId = itemId, ToItemId = itemId, Kind = "atmosphere" });

        Rejected.OnSave(db, Rejected.Check("CK_ItemLinks_NotSelf"));
    }

    [Fact]
    public void Duplicate_link_is_rejected()
    {
        var (filmId, bookId) = AddLinkedFilmAndBook();
        using var db = _db.New();
        db.Add(new ItemLink { FromItemId = filmId, ToItemId = bookId, Kind = "adaptation" });

        Rejected.OnSave(db, Rejected.Unique("ItemLinks.FromItemId", "ItemLinks.ToItemId", "ItemLinks.Kind"));
    }
}
