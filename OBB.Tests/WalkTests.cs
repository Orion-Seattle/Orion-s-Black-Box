using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Core.Modules.Video;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

/// <summary>Прогулки владельца по архиву: всё начинается с названия и идёт по связям.</summary>
public sealed class WalkTests : IDisposable
{
    private readonly ToyDb _db = new();

    public void Dispose() => _db.Dispose();

    private static string[] Titles(IEnumerable<Subject> pages) =>
        pages.Select(p => p.GetDisplayTitle()).ToArray();

    [Fact]
    public void Film_to_actor_to_another_film_of_theirs()
    {
        var thing = Make.Film();
        var escape = Make.Film("Побег из Нью-Йорка", "Escape from New York");
        var russell = Make.Person();
        _db.Save(
            new Link(thing, russell, VideoLinks.Actor),
            new Link(escape, russell, VideoLinks.Actor));

        var start = _db.Find("The Thing", FilmKinds.Film);
        var actor = Assert.Single(_db.Follow(start, VideoLinks.Actor));
        Assert.Equal("Курт Рассел / Kurt Russell", actor.GetDisplayTitle());

        var other = Assert.Single(_db.Back(actor, VideoLinks.Actor), f => f.Id != start.Id);
        Assert.Equal("Побег из Нью-Йорка / Escape from New York", other.GetDisplayTitle());
    }

    [Fact]
    public void Film_to_atmosphere_to_song_to_album_to_group()
    {
        var thing = Make.Film();
        var cold = Make.Page(CoreKinds.Atmosphere, "Ледяная паранойя");
        var song = Make.Page(MusicModule.Song, "Холод");
        var album = Make.Page(MusicModule.Album, "Зимний альбом");
        var group = Make.Page(CoreKinds.Group, "Полярники");
        _db.Save(
            new Link(thing, cold, "atmosphere"),
            new Link(song, cold, "atmosphere"),
            new Link(album, song, MusicModule.Track) { Position = 1 },
            new Link(album, group, MusicModule.Performer));

        var start = _db.Find("The Thing", FilmKinds.Film);
        var atmosphere = Assert.Single(_db.Follow(start, "atmosphere"));
        var found = Assert.Single(_db.Back(atmosphere, "atmosphere"), p => p.Kind == MusicModule.Song);
        var from = Assert.Single(_db.Back(found, MusicModule.Track));
        var band = Assert.Single(_db.Follow(from, MusicModule.Performer));

        Assert.Equal(
            ["Ледяная паранойя", "Холод", "Зимний альбом", "Полярники"],
            Titles([atmosphere, found, from, band]));
    }

    [Fact]
    public void Film_to_book_to_author_and_to_audiobook_to_narrator()
    {
        var thing = Make.Film();
        var book = Make.Page(Book.KindKey, "Кто идёт?", "Who Goes There?");
        var author = Make.Person("Джон Кэмпбелл", "John W. Campbell");
        var audiobook = Make.Page(AudiobookModule.Audiobook, "Кто идёт? (аудио)");
        var narrator = Make.Person("Чтец", null);
        _db.Save(
            new Link(thing, book, BookModule.Adaptation),
            new Link(book, author, BookModule.Author),
            new Link(audiobook, book, AudiobookModule.RecordingOf),
            new Link(audiobook, narrator, AudiobookModule.Narrator));

        var start = _db.Find("The Thing", FilmKinds.Film);
        var basedOn = Assert.Single(_db.Follow(start, BookModule.Adaptation));
        var writer = Assert.Single(_db.Follow(basedOn, BookModule.Author));
        var recording = Assert.Single(_db.Back(basedOn, AudiobookModule.RecordingOf));
        var reader = Assert.Single(_db.Follow(recording, AudiobookModule.Narrator));

        Assert.Equal(
            ["Кто идёт? / Who Goes There?", "Джон Кэмпбелл / John W. Campbell", "Кто идёт? (аудио)", "Чтец"],
            Titles([basedOn, writer, recording, reader]));
    }

    [Fact]
    public void One_person_page_is_actor_author_and_performer()
    {
        var person = Make.Person("Том Уэйтс", "Tom Waits");
        var film = Make.Film("Вне закона", "Down by Law");
        var book = Make.Page(Book.KindKey, "Стихи");
        var song = Make.Page(MusicModule.Song, "Время", "Time");
        var role = new Link(film, person, VideoLinks.Actor);
        _db.Save(
            new Person(person) { Born = new PartialDate(1949) },
            role,
            new CastRole(role, "Зак"),
            new Link(book, person, BookModule.Author),
            new Link(song, person, MusicModule.Performer));

        using (var db = _db.New())
        {
            Assert.Single(db.Subjects, s => s.Kind == CoreKinds.Person);
            Assert.Equal(person.Id, Assert.Single(db.People).SubjectId);
        }

        var page = _db.Find("Tom Waits", CoreKinds.Person);
        Assert.Equal(["Вне закона / Down by Law"], Titles(_db.Back(page, VideoLinks.Actor)));
        Assert.Equal(["Стихи"], Titles(_db.Back(page, BookModule.Author)));
        Assert.Equal(["Время / Time"], Titles(_db.Back(page, MusicModule.Performer)));
    }

    [Fact]
    public void Franchise_includes_works_of_different_modules_in_order()
    {
        var franchise = Make.Page(CoreKinds.Franchise, "Ведьмак");
        var book = Make.Page(Book.KindKey, "Последнее желание");
        var game = Make.Page(GameModule.Game, "Дикая Охота");
        var series = Make.Page(SeriesModule.Series, "Ведьмак (сериал)");
        var film = Make.Film("Ведьмак (фильм)", null);
        // Порядок добавления не совпадает с порядком показа.
        _db.Save(
            new Link(franchise, film, "includes") { Position = 4 },
            new Link(franchise, game, "includes") { Position = 2 },
            new Link(franchise, book, "includes") { Position = 1 },
            new Link(franchise, series, "includes") { Position = 3 });

        var start = _db.Find("Ведьмак", CoreKinds.Franchise);
        var parts = _db.Follow(start, "includes");

        Assert.Equal(
            [Book.KindKey, GameModule.Game, SeriesModule.Series, FilmKinds.Film],
            parts.Select(p => p.Kind));
        Assert.Equal(["Ведьмак"], Titles(_db.Back(parts[1], "includes")));
    }

    [Fact]
    public void Owners_own_link_kind_reads_the_same_from_both_sides()
    {
        const string childhood = "childhood";
        var song = Make.Page(MusicModule.Song, "Колыбельная");
        var actor = Make.Person();
        _db.Save(song, actor);

        using (var db = _db.New())
        {
            db.Add(new LinkKind { Key = childhood, NameRu = "напоминает детство", IsCustom = true });
            db.Add(new LinkRule { LinkKind = childhood, FromKind = MusicModule.Song, ToKind = CoreKinds.Person });
            db.SaveChanges();
        }

        using (var db = _db.New())
        {
            var from = db.Subjects.Single(s => s.Id == song.Id);
            var to = db.Subjects.Single(s => s.Id == actor.Id);
            db.Add(new Link(from, to, childhood));
            db.SaveChanges();
        }

        var start = _db.Find("Колыбельная", MusicModule.Song);
        var reminded = Assert.Single(_db.Follow(start, childhood));
        Assert.Equal(actor.Id, reminded.Id);
        Assert.Equal(song.Id, Assert.Single(_db.Back(reminded, childhood)).Id);

        using var check = _db.New();
        var kind = check.LinkKinds.Single(k => k.Key == childhood);
        Assert.Equal(("напоминает детство", null, null, null),
            (kind.NameRu, kind.NameEn, kind.ReverseNameRu, kind.ReverseNameEn));
    }

    [Fact]
    public void Link_carries_note_strength_and_dates()
    {
        var group = Make.Page(CoreKinds.Group, "Группа");
        var musician = Make.Person("Музыкант", null);
        _db.Save(new Link(group, musician, "member")
        {
            Note = "Лучшие годы группы",
            Strength = 5,
            Started = new PartialDate(1977),
            Ended = new PartialDate(1981, 3, 15)
        });

        using var db = _db.New();
        var page = db.Subjects
            .Include(s => s.LinksTo).ThenInclude(l => l.From).ThenInclude(s => s.Titles)
            .Single(s => s.Id == musician.Id);
        var link = Assert.Single(page.LinksTo);

        Assert.Equal("Группа", link.From.GetDisplayTitle());
        Assert.Equal("Лучшие годы группы", link.Note);
        Assert.Equal(5, link.Strength);
        Assert.Equal(new PartialDate(1977), link.Started);
        Assert.Equal(new PartialDate(1981, 3, 15), link.Ended);
    }
}
