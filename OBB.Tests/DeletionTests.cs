using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class DeletionTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private sealed record Archive(Guid Film, Guid Other, Guid Actor, Guid Publisher, Guid Translator, Guid Disk);

    /// <summary>Фильм со всем, что бывает у страницы, и соседние страницы вокруг.</summary>
    private Archive AddArchive(bool withImpression)
    {
        using var db = _db.New();
        var film = Make.Film();
        var other = Make.Film("Чужой", "Alien");
        var actor = Make.Person();
        var publisher = Make.Page(CoreKinds.Company, "Издатель");
        var translator = Make.Page(CoreKinds.Company, "Студия озвучивания");
        var franchise = Make.Page(CoreKinds.Franchise, "Франшиза");
        var disk = Make.Disk();
        var work = Make.Work(film);
        var copy = Make.Copy(work);
        copy.Publisher = publisher;
        var part = Make.Part(copy);
        var file = Make.StoredFile(part, disk);
        var video = new VideoPart { CopyPart = part, Width = 1920, Height = 1080, DurationSeconds = 6500 };
        var cast = new Link(film, actor, VideoLinks.Actor);
        db.AddRange(
            other,
            new Image { Subject = film, RelativePath = "thing.jpg" },
            cast,
            new CastRole(cast, "Макриди"),
            new Link(franchise, film, "includes"),
            new Link(other, film, "same_mood"),
            new PartContent { CopyPart = part, Work = work, Position = 1 },
            new FileCheck { File = file, CheckedAt = DateTime.UtcNow, Result = FileCheckResult.Ok },
            new AudioTrack
            {
                VideoPart = video, Position = 1, Codec = AudioCodec.Ac3, Channels = "5.1", Translator = translator
            },
            new SubtitleTrack { VideoPart = video, Position = 1, Format = SubtitleFormat.Srt });
        if (withImpression)
            db.Add(new Impression { Subject = film, Text = "Лучший холод в кино" });
        db.SaveChanges();
        return new(film.Id, other.Id, actor.Id, publisher.Id, translator.Id, disk.Id);
    }

    private static int[] Counts(ObbDbContext db) =>
    [
        db.Subjects.Count(), db.Titles.Count(), db.Images.Count(), db.Links.Count(), db.CastRoles.Count(),
        db.Works.Count(), db.Copies.Count(), db.CopyParts.Count(), db.PartContents.Count(), db.Files.Count(),
        db.FileChecks.Count(), db.VideoParts.Count(), db.AudioTracks.Count(), db.SubtitleTracks.Count(),
        db.Disks.Count()
    ];

    private int[] Counts()
    {
        using var db = _db.New();
        return Counts(db);
    }

    [Fact]
    public void Page_with_impressions_cannot_be_deleted()
    {
        var archive = AddArchive(withImpression: true);
        var before = Counts();

        using (var db = _db.New())
        {
            db.Remove(db.Subjects.Single(s => s.Id == archive.Film));
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        Assert.Equal(before, Counts());
        using var check = _db.New();
        Assert.Equal(archive.Film, Assert.Single(check.Impressions).SubjectId);
    }

    [Fact]
    public void Page_with_loaded_impressions_cannot_be_deleted()
    {
        var archive = AddArchive(withImpression: true);
        var before = Counts();

        using (var db = _db.New())
        {
            var page = db.Subjects.Include(s => s.Impressions).Single(s => s.Id == archive.Film);
            // Отказывает сам EF, ещё до запроса к базе: связь впечатления со страницей обязательна.
            var error = Assert.Throws<InvalidOperationException>(() =>
            {
                db.Remove(page);
                db.SaveChanges();
            });
            Assert.Contains("'Subject' and 'Impression'", error.Message);
        }

        Assert.Equal(before, Counts());
        using var check = _db.New();
        Assert.Equal(archive.Film, Assert.Single(check.Impressions).SubjectId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Deleting_a_page_removes_everything_of_it_and_nothing_else(bool loaded)
    {
        var archive = AddArchive(withImpression: false);
        Assert.All(Counts(), count => Assert.NotEqual(0, count));

        using (var db = _db.New())
        {
            if (loaded)
            {
                db.Titles.Load();
                db.Images.Load();
                db.Links.Load();
                db.CastRoles.Load();
                db.Works.Include(w => w.Copies).ThenInclude(c => c.Parts).ThenInclude(p => p.Files)
                    .ThenInclude(f => f.Checks).Load();
                db.PartContents.Load();
                db.VideoParts.Include(v => v.AudioTracks).Include(v => v.SubtitleTracks).Load();
            }

            db.Remove(db.Subjects.Single(s => s.Id == archive.Film));
            db.SaveChanges();
        }

        using var check = _db.New();
        // Остаются: чужой фильм, актёр, издатель, студия, франшиза и диск.
        Assert.Equal([5, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1], Counts(check));
        Assert.DoesNotContain(check.Subjects, s => s.Id == archive.Film);
        Assert.DoesNotContain(check.Titles, t => t.SubjectId == archive.Film);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Publisher_in_use_cannot_be_deleted(bool loaded)
    {
        var archive = AddArchive(withImpression: false);
        var before = Counts();

        using (var db = _db.New())
        {
            var copy = loaded ? db.Copies.Include(c => c.Publisher).Single() : null;
            db.Remove(db.Subjects.Single(s => s.Id == archive.Publisher));

            Rejected.OnSave(db, Rejected.ForeignKey);
            if (copy is not null)
                Assert.Equal(archive.Publisher, copy.PublisherId);
        }

        Assert.Equal(before, Counts());
        using var check = _db.New();
        Assert.Equal(archive.Publisher, Assert.Single(check.Copies).PublisherId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Translator_in_use_cannot_be_deleted(bool loaded)
    {
        var archive = AddArchive(withImpression: false);
        var before = Counts();

        using (var db = _db.New())
        {
            var track = loaded ? db.AudioTracks.Include(t => t.Translator).Single() : null;
            db.Remove(db.Subjects.Single(s => s.Id == archive.Translator));

            Rejected.OnSave(db, Rejected.ForeignKey);
            if (track is not null)
                Assert.Equal(archive.Translator, track.TranslatorId);
        }

        Assert.Equal(before, Counts());
        using var check = _db.New();
        Assert.Equal(archive.Translator, Assert.Single(check.AudioTracks).TranslatorId);
    }

    [Fact]
    public void Disk_with_files_cannot_be_deleted()
    {
        var archive = AddArchive(withImpression: false);
        var before = Counts();

        using (var db = _db.New())
        {
            db.Remove(db.Disks.Single(d => d.Id == archive.Disk));
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        Assert.Equal(before, Counts());
    }

    [Fact]
    public void Disk_with_loaded_files_cannot_be_deleted()
    {
        var archive = AddArchive(withImpression: false);
        var before = Counts();

        using (var db = _db.New())
        {
            var disk = db.Disks.Include(d => d.Files).Single(d => d.Id == archive.Disk);
            var error = Assert.Throws<InvalidOperationException>(() =>
            {
                db.Remove(disk);
                db.SaveChanges();
            });
            Assert.Contains("'Disk' and 'StoredFile'", error.Message);
        }

        Assert.Equal(before, Counts());
    }

    [Theory]
    [InlineData("film")]
    [InlineData(CoreKinds.Person)]
    [InlineData(CoreKinds.Franchise)]
    public void Impression_can_be_written_on_any_page(string kind)
    {
        using (var db = _db.New())
        {
            db.Add(new Impression { Subject = Make.Page(kind, "Страница"), Text = "Размышление" });
            db.SaveChanges();
        }

        using var check = _db.New();
        var saved = check.Impressions.Include(i => i.Subject).Single();
        Assert.Equal((kind, "Размышление"), (saved.Subject.Kind, saved.Text));
    }
}
