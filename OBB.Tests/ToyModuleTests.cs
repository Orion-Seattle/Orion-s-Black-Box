using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.DAL.Modules.Films;
using OBB.DAL.Modules.Video;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class ToyModuleTests : IDisposable
{
    private readonly ToyDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Series_seasons_and_episodes_are_ordered_and_share_actors_with_films()
    {
        var series = Make.Page(SeriesModule.Series, "Сериал");
        var season = Make.Page(SeriesModule.Season, "Сезон 1");
        var first = Make.Page(SeriesModule.Episode, "Пилот");
        var second = Make.Page(SeriesModule.Episode, "Вторая");
        var actor = Make.Person();
        _db.Save(
            new Link(series, season, SeriesModule.HasSeason) { Position = 1 },
            new Link(season, second, SeriesModule.HasEpisode) { Position = 2 },
            new Link(season, first, SeriesModule.HasEpisode) { Position = 1 },
            new Link(series, actor, VideoLinks.Actor));

        var found = Assert.Single(_db.Follow(series, SeriesModule.HasSeason));
        Assert.Equal(["Пилот", "Вторая"],
            _db.Follow(found, SeriesModule.HasEpisode).Select(e => e.GetDisplayTitle()));
        Assert.Equal(actor.Id, Assert.Single(_db.Follow(series, VideoLinks.Actor)).Id);
    }

    [Fact]
    public void Book_row_keeps_its_own_columns()
    {
        var page = Make.Page(Book.KindKey, "Кто идёт?");
        _db.Save(new Book { Subject = page, PageCount = 120 });

        using var check = _db.New();
        var book = check.Books.Include(b => b.Subject).ThenInclude(s => s.Titles).Single();

        Assert.Equal((page.Id, Book.KindKey, 120), (book.SubjectId, book.Kind, book.PageCount));
        Assert.Equal("Кто идёт?", book.Subject.GetDisplayTitle());
    }

    [Fact]
    public void Game_has_a_developer_and_a_platform_per_copy()
    {
        var page = Make.Page(GameModule.Game, "Дикая Охота");
        var studio = Make.Page(CoreKinds.Company, "CD Projekt");
        var work = Make.Work(page, 2015);
        _db.Save(
            new Link(page, studio, GameModule.Developer),
            new GameCopy { Copy = Make.Copy(work), Platform = "PC" },
            new GameCopy { Copy = Make.Copy(work), Platform = "PS5" });

        Assert.Equal(studio.Id, Assert.Single(_db.Follow(page, GameModule.Developer)).Id);

        using var check = _db.New();
        Assert.Equal(["PC", "PS5"],
            check.GameCopies.Where(g => g.Copy.WorkId == page.Id).Select(g => g.Platform).AsEnumerable().Order());
    }

    [Fact]
    public void Two_modules_bringing_one_link_kind_produce_one_row()
    {
        using var db = _db.New();

        var adaptation = Assert.Single(db.LinkKinds, k => k.Key == BookModule.Adaptation);
        Assert.Equal("По книге", adaptation.NameRu);
        Assert.Equal([FilmKinds.Film, GameModule.Game],
            db.LinkRules.Where(r => r.LinkKind == BookModule.Adaptation)
                .Select(r => r.FromKind).AsEnumerable().Order());
    }

    private sealed class ConflictingModule : IArchiveModule
    {
        public IReadOnlyCollection<SubjectKind> SubjectKinds =>
            [new() { Key = FilmKinds.Film, NameRu = "Плёнка", NameEn = "Film stock" }];
    }

    private sealed class ConflictingDbContext(DbContextOptions<ConflictingDbContext> options) : ObbDbContext(options)
    {
        protected override IReadOnlyList<IArchiveModule> Modules =>
            [new VideoModule(), new FilmsModule(), new ConflictingModule()];
    }

    [Fact]
    public void Two_modules_cannot_give_one_key_different_meanings()
    {
        using var db = new ConflictingDbContext(
            new DbContextOptionsBuilder<ConflictingDbContext>().UseSqlite("Data Source=:memory:").Options);

        var error = Assert.Throws<InvalidOperationException>(() => db.Model);
        Assert.Contains($"«{FilmKinds.Film}»", error.Message);
    }

    [Fact]
    public void Film_and_game_can_both_be_based_on_one_book()
    {
        var book = Make.Page(Book.KindKey, "Книга");
        var film = Make.Film();
        var game = Make.Page(GameModule.Game, "Игра");
        _db.Save(new Link(film, book, BookModule.Adaptation), new Link(game, book, BookModule.Adaptation));

        Assert.Equal(new[] { film.Id, game.Id }.Order(),
            _db.Back(book, BookModule.Adaptation).Select(s => s.Id).Order());
    }

    [Fact]
    public void Genre_and_atmosphere_can_be_attached_to_every_other_kind()
    {
        var genre = Make.Page(CoreKinds.Genre, "Жанр");
        var atmosphere = Make.Page(CoreKinds.Atmosphere, "Атмосфера");
        List<string> kinds;
        using (var db = _db.New())
        {
            kinds = db.SubjectKinds.Select(k => k.Key).AsEnumerable()
                .Where(k => k is not (CoreKinds.Genre or CoreKinds.Atmosphere))
                .ToList();
            db.AddRange(genre, atmosphere);
            foreach (var kind in kinds)
            {
                var page = Make.Page(kind, "Страница " + kind);
                db.AddRange(new Link(page, genre, "genre"), new Link(page, atmosphere, "atmosphere"));
            }

            db.SaveChanges();
        }

        Assert.Equal(13, kinds.Count);
        Assert.Equal(kinds.Order(), _db.Back(genre, "genre").Select(s => s.Kind).Order());
        Assert.Equal(kinds.Order(), _db.Back(atmosphere, "atmosphere").Select(s => s.Kind).Order());
    }
}
