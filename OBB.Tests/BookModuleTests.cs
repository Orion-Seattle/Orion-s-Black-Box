using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class BookModuleTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public BookModuleTests()
    {
        _connection.Open();
        using var db = New();
        db.Database.EnsureCreated();
    }

    public void Dispose() => _connection.Dispose();

    private BookDbContext New() =>
        new(new DbContextOptionsBuilder<BookDbContext>().UseSqlite(_connection).Options);

    private static Book MakeBook() =>
        new() { Item = Make.Item(Book.KindKey, "Кто идёт?", "Who Goes There?", 1938), PageCount = 120, Isbn = "978-0" };

    [Fact]
    public void Book_kind_and_roles_are_added_without_duplicates()
    {
        using var db = New();

        Assert.Equal(["book", "film"], db.ItemKinds.Select(k => k.Key).AsEnumerable().Order());
        Assert.True(db.CreditRoles.Any(r => r.Key == "author"));
        Assert.Equal("Композитор", Assert.Single(db.CreditRoles.Where(r => r.Key == "composer")).NameRu);
    }

    [Fact]
    public void Application_context_knows_nothing_about_books()
    {
        using var normal = new TestDb();
        using var db = normal.New();

        Assert.DoesNotContain(db.ItemKinds, k => k.Key == Book.KindKey);
        Assert.DoesNotContain(db.CreditRoles, r => r.Key == "author");
    }

    [Fact]
    public void Book_is_saved_with_its_author()
    {
        int bookId;
        using (var db = New())
        {
            var book = MakeBook();
            db.AddRange(book, new Credit
            {
                Item = book.Item, Person = new Person { NameOriginal = "John W. Campbell" }, Role = "author", Position = 1
            });
            db.SaveChanges();
            bookId = book.ItemId;
        }

        using var check = New();
        var saved = check.Books
            .Include(b => b.Item).ThenInclude(i => i.Credits).ThenInclude(c => c.Person)
            .Single(b => b.ItemId == bookId);
        Assert.Equal((120, "978-0", "book"), (saved.PageCount, saved.Isbn, saved.Kind));
        var credit = Assert.Single(saved.Item.Credits);
        Assert.Equal(("author", "John W. Campbell"), (credit.Role, credit.Person.NameOriginal));
    }

    [Fact]
    public void Book_and_film_share_links_disk_and_atmosphere()
    {
        int bookId, filmId, diskId;
        using (var db = New())
        {
            var book = MakeBook();
            var film = Make.Film();
            var disk = Make.Disk();
            var cold = new Atmosphere { NameRu = "Ледяная паранойя", NameEn = "Frozen paranoia" };
            db.AddRange(book, film,
                new ItemLink { FromItem = film.Item, ToItem = book.Item, Kind = "atmosphere", Why = "Тот же лёд" },
                Make.StoredFile(Make.Part(Make.Copy(book.Item)), disk, @"Books\who.epub"),
                Make.StoredFile(Make.Part(Make.Copy(film.Item)), disk),
                new ItemAtmosphere { Item = book.Item, Atmosphere = cold, Strength = 4 },
                new ItemAtmosphere { Item = film.Item, Atmosphere = cold, Strength = 5 });
            db.SaveChanges();
            (bookId, filmId, diskId) = (book.ItemId, film.ItemId, disk.Id);
        }

        using var check = New();
        var link = Assert.Single(check.ItemLinks);
        Assert.Equal((filmId, bookId), (link.FromItemId, link.ToItemId));

        var onDisk = check.Files.Where(f => f.DiskId == diskId).Select(f => f.CopyPart.Copy.ItemId).ToList();
        Assert.Equal(new[] { bookId, filmId }.Order(), onDisk.Order());

        var likeTheFilm = check.ItemAtmospheres
            .Where(a => a.ItemId == filmId)
            .SelectMany(a => a.Atmosphere.Items)
            .Where(a => a.ItemId != filmId)
            .Select(a => a.Item.Kind)
            .ToList();
        Assert.Equal([Book.KindKey], likeTheFilm);
    }

    private int AddBareItem(string kind)
    {
        using var db = New();
        var item = Make.Item(kind, "Вещь", "Thing");
        db.Add(item);
        db.SaveChanges();
        return item.Id;
    }

    [Fact]
    public void Book_row_cannot_be_attached_to_a_film_item()
    {
        var filmItem = AddBareItem(Film.KindKey);
        using var db = New();
        db.Add(new Book { ItemId = filmItem, PageCount = 1 });

        Rejected.OnSave(db, Rejected.ForeignKey);
    }

    [Fact]
    public void Film_row_cannot_be_attached_to_a_book_item()
    {
        var bookItem = AddBareItem(Book.KindKey);
        using var db = New();
        db.Add(new Film { ItemId = bookItem });

        Rejected.OnSave(db, Rejected.ForeignKey);
    }

    [Fact]
    public void Book_row_cannot_take_the_kind_of_a_film_item()
    {
        var filmItem = AddBareItem(Film.KindKey);
        using var db = New();

        Rejected.OnSql(db,
            $"INSERT INTO Books (ItemId, Kind, PageCount) VALUES ({filmItem}, 'film', 1)",
            Rejected.Check("CK_Books_Kind"));
    }
}
