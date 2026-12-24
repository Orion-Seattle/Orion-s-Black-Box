using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class TrashTests : IDisposable
{
    private static readonly string[] Trash = [ModelBuilderExtensions.TrashFilter];

    private readonly TestDb _db = new();
    private readonly Guid _film;
    private readonly Guid _actor;
    private readonly Guid _franchise;

    /// <summary>Фильм со всем, что бывает у страницы, актёр с ролью и франшиза.</summary>
    public TrashTests()
    {
        using var db = _db.New();
        var film = Make.Film();
        var actor = Make.Person();
        var franchise = Make.Page(CoreKinds.Franchise, "Франшиза");
        var work = Make.Work(film);
        var part = Make.Part(Make.Copy(work));
        var file = Make.StoredFile(part, Make.Disk());
        var video = new VideoPart { CopyPart = part, Width = 1920, Height = 1080, DurationSeconds = 6500 };
        var cast = new Link(film, actor, VideoLinks.Actor) { Note = "главный", Strength = 5 };
        db.AddRange(
            new Person(actor) { Born = new PartialDate(1951, 3, 17) },
            new Image { Subject = film, RelativePath = "thing.jpg" },
            cast,
            new CastRole(cast, "Макриди"),
            new Link(franchise, film, "includes"),
            new PartContent { CopyPart = part, Work = work, Position = 1 },
            new FileCheck { File = file, CheckedAt = DateTime.UtcNow, Result = FileCheckResult.Ok },
            new AudioTrack { VideoPart = video, Position = 1, Codec = AudioCodec.Ac3, Channels = "5.1" },
            new SubtitleTrack { VideoPart = video, Position = 1, Format = SubtitleFormat.Srt },
            new Impression { Subject = film, Text = "Лучший холод в кино" });
        db.SaveChanges();
        (_film, _actor, _franchise) = (film.Id, actor.Id, franchise.Id);
    }

    public void Dispose() => _db.Dispose();

    private static Subject Find(ObbDbContext db, Guid id) =>
        db.Subjects.IgnoreQueryFilters(Trash).Single(s => s.Id == id);

    private void Change(Guid id, Action<Subject> change)
    {
        using var db = _db.New();
        change(Find(db, id));
        db.SaveChanges();
    }

    private void MoveToTrash(Guid id) => Change(id, p => p.MoveToTrash());

    private void Restore(Guid id) => Change(id, p => p.Restore());

    /// <summary>Что видно и что есть на самом деле, по таблицам.</summary>
    private static int[] Rows(ObbDbContext db, bool withTrash)
    {
        int Count<T>(IQueryable<T> rows) where T : class =>
            (withTrash ? rows.IgnoreQueryFilters(Trash) : rows).Count();

        return
        [
            Count(db.Subjects), Count(db.Titles), Count(db.Images), Count(db.Links), Count(db.Works),
            Count(db.Copies), Count(db.PartContents), Count(db.CastRoles), Count(db.Impressions), Count(db.People)
        ];
    }

    private static int[] Files(ObbDbContext db) =>
    [
        db.CopyParts.Count(), db.Files.Count(), db.FileChecks.Count(), db.VideoParts.Count(),
        db.AudioTracks.Count(), db.SubtitleTracks.Count(), db.Disks.Count()
    ];

    [Fact]
    public void Trashed_page_disappears_with_its_rows_but_nothing_is_lost()
    {
        int[] all, files;
        using (var db = _db.New())
            (all, files) = (Rows(db, withTrash: false), Files(db));
        Assert.Equal([3, 5, 1, 2, 1, 1, 1, 1, 1, 1], all);
        Assert.All(files, count => Assert.Equal(1, count));

        MoveToTrash(_film);

        using var check = _db.New();
        Assert.Equal([2, 3, 0, 0, 0, 0, 0, 0, 0, 1], Rows(check, withTrash: false));
        Assert.Equal(all, Rows(check, withTrash: true));
        Assert.Equal(files, Files(check));
        Assert.DoesNotContain(check.Subjects, s => s.Id == _film);
    }

    [Fact]
    public void Trashed_person_hides_the_person_row_and_the_roles()
    {
        MoveToTrash(_actor);

        using var check = _db.New();
        Assert.Empty(check.People);
        Assert.Empty(check.CastRoles);
        Assert.Equal("includes", Assert.Single(check.Links).Kind);
        Assert.Single(check.People.IgnoreQueryFilters(Trash));
        Assert.Single(check.CastRoles.IgnoreQueryFilters(Trash));
    }

    [Fact]
    public void Other_pages_do_not_include_links_with_a_trashed_page()
    {
        MoveToTrash(_film);

        using var check = _db.New();
        Assert.Empty(check.Subjects.Include(s => s.LinksTo).Single(s => s.Id == _actor).LinksTo);
        Assert.Empty(check.Subjects.Include(s => s.LinksFrom).Single(s => s.Id == _franchise).LinksFrom);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Restore_returns_everything_as_it_was(bool sameContext)
    {
        List<string> before;
        int[] visible;
        using (var db = _db.New())
            (before, visible) = (Dump.Of(db, "Changes", "ChangeFields"), Rows(db, withTrash: false));

        if (sameContext)
        {
            using var db = _db.New();
            var page = Find(db, _film);
            page.MoveToTrash();
            db.SaveChanges();
            page.Restore();
            db.SaveChanges();
        }
        else
        {
            MoveToTrash(_film);
            Restore(_film);
        }

        using var check = _db.New();
        Assert.Equal(before, Dump.Of(check, "Changes", "ChangeFields"));
        Assert.Equal(visible, Rows(check, withTrash: false));
    }

    [Fact]
    public void Link_stays_hidden_until_both_pages_are_restored()
    {
        MoveToTrash(_film);
        MoveToTrash(_actor);
        Restore(_film);

        using (var check = _db.New())
        {
            Assert.Equal("includes", Assert.Single(check.Links).Kind);
            Assert.Empty(check.CastRoles);
            Assert.Empty(check.Subjects.Include(s => s.LinksFrom).Single(s => s.Id == _film).LinksFrom);
        }

        Restore(_actor);

        using var after = _db.New();
        Assert.Equal(2, after.Links.Count());
        Assert.Single(after.CastRoles);
    }

    [Fact]
    public void Trashing_twice_keeps_the_first_date()
    {
        MoveToTrash(_film);
        DateTime first;
        int records;
        using (var db = _db.New())
            (first, records) = (Find(db, _film).DeletedAt!.Value, db.Changes.Count());

        Thread.Sleep(20);
        MoveToTrash(_film);

        using var check = _db.New();
        Assert.Equal(first, Find(check, _film).DeletedAt);
        Assert.Equal(records, check.Changes.Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Page_is_purged_only_from_a_saved_trash(bool trashedInTheSameSave)
    {
        List<string> before;
        using (var db = _db.New())
            before = Dump.Of(db);

        using (var db = _db.New())
        {
            var page = Find(db, _film);
            if (trashedInTheSameSave)
                page.MoveToTrash();
            db.Remove(page);

            Assert.Throws<InvalidOperationException>(() => db.SaveChanges());
        }

        using var check = _db.New();
        Assert.Equal(before, Dump.Of(check));
    }

    [Fact]
    public void Trashed_publisher_does_not_hide_the_copy()
    {
        var publisher = Make.Page(CoreKinds.Company, "Издатель");
        using (var db = _db.New())
        {
            db.Copies.Single().Publisher = publisher;
            db.SaveChanges();
        }

        MoveToTrash(publisher.Id);

        using var check = _db.New();
        var copy = check.Copies.Include(c => c.Publisher).Single();
        Assert.Equal(publisher.Id, copy.PublisherId);
        Assert.Null(copy.Publisher);
    }

    [Fact]
    public void Trashed_page_hides_the_module_row_too()
    {
        using var toy = new ToyDb();
        var page = Make.Page(Book.KindKey, "Кто идёт?");
        toy.Save(new Book { Subject = page, PageCount = 120 });
        using (var db = toy.New())
        {
            db.Subjects.Single().MoveToTrash();
            db.SaveChanges();
        }

        using var check = toy.New();
        Assert.Empty(check.Books);
        Assert.Equal(120, Assert.Single(check.Books.IgnoreQueryFilters(Trash)).PageCount);
    }
}
