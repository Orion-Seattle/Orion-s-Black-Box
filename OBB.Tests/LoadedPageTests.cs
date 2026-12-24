using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

/// <summary>Новая строка, добавленная к уже загруженной странице, должна вставляться, а не обновляться.</summary>
public sealed class LoadedPageTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly Guid _filmId;
    private readonly Guid _otherId;

    public LoadedPageTests()
    {
        using var db = _db.New();
        var film = Make.Film();
        var other = Make.Film("Чужой", "Alien");
        db.AddRange(Make.Work(film), other);
        db.SaveChanges();
        (_filmId, _otherId) = (film.Id, other.Id);
    }

    public void Dispose() => _db.Dispose();

    private void Change(Action<OBB.DAL.ObbDbContext, Subject> change)
    {
        using var db = _db.New();
        var film = db.Subjects
            .Include(s => s.Titles)
            .Include(s => s.Images)
            .Include(s => s.LinksFrom)
            .Include(s => s.Impressions)
            .Single(s => s.Id == _filmId);
        change(db, film);
        db.SaveChanges();
    }

    [Fact]
    public void New_link_is_inserted()
    {
        Change((db, film) => film.LinksFrom.Add(
            new Link(film, db.Subjects.Single(s => s.Id == _otherId), "same_mood")));

        using var check = _db.New();
        Assert.Equal(_otherId, Assert.Single(check.Links).ToId);
    }

    [Fact]
    public void New_titles_are_inserted()
    {
        Change((_, film) => film.SetTitles(
            new TitleText("Нечто", IsRussian: true),
            new TitleText("The Thing", IsOriginal: true),
            new TitleText("Das Ding")));

        using var check = _db.New();
        Assert.Equal(["Нечто", "The Thing", "Das Ding"],
            check.Titles.Where(t => t.SubjectId == _filmId).OrderBy(t => t.Position).Select(t => t.Text));
    }

    [Fact]
    public void New_image_and_impression_are_inserted()
    {
        Change((_, film) =>
        {
            film.Images.Add(new Image { RelativePath = "thing.jpg" });
            film.Impressions.Add(new Impression { Text = "Холодно" });
        });

        using var check = _db.New();
        Assert.Equal(_filmId, Assert.Single(check.Images).SubjectId);
        Assert.Equal(_filmId, Assert.Single(check.Impressions).SubjectId);
    }

    [Fact]
    public void New_copy_part_and_file_are_inserted()
    {
        using (var db = _db.New())
        {
            var work = db.Works.Include(w => w.Copies).Single(w => w.SubjectId == _filmId);
            work.Copies.Add(new Copy());
            db.SaveChanges();
        }

        using (var db = _db.New())
        {
            var copy = db.Copies.Include(c => c.Parts).Single();
            copy.Parts.Add(new CopyPart { Position = 1 });
            db.SaveChanges();
        }

        using (var db = _db.New())
        {
            var part = db.CopyParts.Include(p => p.Files).Single();
            part.Files.Add(new StoredFile { Disk = Make.Disk(), RelativePath = "thing.mkv" });
            db.SaveChanges();
        }

        using var check = _db.New();
        Assert.Equal(_filmId, Assert.Single(check.Files.Select(f => f.CopyPart.Copy.WorkId)));
    }
}
