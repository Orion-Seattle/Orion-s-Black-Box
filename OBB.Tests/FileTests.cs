using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class FileTests : IDisposable
{
    private readonly ToyDb _db = new();

    public void Dispose() => _db.Dispose();

    private Work AddWork(string kind, string title)
    {
        var work = Make.Work(Make.Page(kind, title));
        _db.Save(work);
        return work;
    }

    /// <summary>Пути файлов, в которых лежит произведение, найденные через ContainedIn.</summary>
    private List<string> FilesContaining(Guid workId)
    {
        using var db = _db.New();
        return db.Works.Where(w => w.SubjectId == workId)
            .SelectMany(w => w.ContainedIn)
            .SelectMany(c => c.CopyPart.Files)
            .Select(f => f.RelativePath)
            .ToList();
    }

    [Fact]
    public void One_album_file_holds_several_songs()
    {
        var album = Make.Work(Make.Page(MusicModule.Album, "Альбом"));
        var first = Make.Work(Make.Page(MusicModule.Song, "Первая"));
        var second = Make.Work(Make.Page(MusicModule.Song, "Вторая"));
        var part = Make.Part(Make.Copy(album));
        _db.Save(
            Make.StoredFile(part, Make.Disk(), @"Music\album.flac"),
            new PartContent { CopyPart = part, Work = first, Position = 1 },
            new PartContent { CopyPart = part, Work = second, Position = 2 });

        Assert.Equal([@"Music\album.flac"], FilesContaining(second.SubjectId));

        using var check = _db.New();
        Assert.Equal(["Первая", "Вторая"], check.PartContents
            .Where(c => c.CopyPartId == part.Id)
            .OrderBy(c => c.Position)
            .SelectMany(c => c.Work.Subject.Titles)
            .Select(t => t.Text));
        Assert.Equal(album.SubjectId, Assert.Single(check.Copies).WorkId);
    }

    [Fact]
    public void One_file_holds_two_episodes()
    {
        // Копия принадлежит сезону: иначе удаление страницы одной серии забрало бы файл другой.
        var season = Make.Work(Make.Page(SeriesModule.Season, "Сезон"));
        var first = Make.Work(Make.Page(SeriesModule.Episode, "Первая"));
        var second = Make.Work(Make.Page(SeriesModule.Episode, "Вторая"));
        var part = Make.Part(Make.Copy(season));
        _db.Save(
            Make.StoredFile(part, Make.Disk(), @"Series\s01e01-02.mkv"),
            new PartContent { CopyPart = part, Work = first, Position = 1 },
            new PartContent { CopyPart = part, Work = second, Position = 2 });

        Assert.Equal([@"Series\s01e01-02.mkv"], FilesContaining(first.SubjectId));
        Assert.Equal([@"Series\s01e01-02.mkv"], FilesContaining(second.SubjectId));

        using (var db = _db.New())
        {
            var page = db.Subjects.Single(s => s.Id == first.SubjectId);
            page.MoveToTrash();
            db.SaveChanges();
            db.Remove(page);
            db.SaveChanges();
        }

        Assert.Equal([@"Series\s01e01-02.mkv"], FilesContaining(second.SubjectId));
    }

    [Fact]
    public void Two_songs_cannot_take_one_place_in_a_file()
    {
        var album = Make.Work(Make.Page(MusicModule.Album, "Альбом"));
        var part = Make.Part(Make.Copy(album));
        using var db = _db.New();
        db.AddRange(
            new PartContent { CopyPart = part, Work = Make.Work(Make.Page(MusicModule.Song, "Первая")), Position = 1 },
            new PartContent { CopyPart = part, Work = Make.Work(Make.Page(MusicModule.Song, "Вторая")), Position = 1 });

        Rejected.OnSave(db, Rejected.Unique("PartContents.CopyPartId", "PartContents.Position"));
    }

    [Fact]
    public void Bdmv_folder_is_one_part_with_an_entry_path()
    {
        var film = Make.Work(Make.Film());
        var part = Make.Part(Make.Copy(film));
        part.Layout = PartLayout.Folder;
        part.EntryPath = @"BDMV\index.bdmv";
        _db.Save(Make.StoredFile(part, Make.Disk(), @"Films\The Thing"));

        using var check = _db.New();
        var saved = check.CopyParts.Include(p => p.Files).Single();

        Assert.Equal((PartLayout.Folder, @"BDMV\index.bdmv"), (saved.Layout, saved.EntryPath));
        Assert.Equal(@"Films\The Thing", Assert.Single(saved.Files).RelativePath);
    }

    private (Guid PartId, Guid DiskId) AddStoredPart()
    {
        var part = Make.Part(Make.Copy(Make.Work(Make.Film())));
        var disk = Make.Disk("001");
        _db.Save(Make.StoredFile(part, disk));
        return (part.Id, disk.Id);
    }

    [Fact]
    public void One_part_lies_on_two_disks()
    {
        var (partId, _) = AddStoredPart();

        using (var db = _db.New())
        {
            db.Add(Make.StoredFile(db.CopyParts.Single(p => p.Id == partId), Make.Disk("002")));
            db.SaveChanges();
        }

        using var check = _db.New();
        Assert.Equal(["001", "002"],
            check.Files.Where(f => f.CopyPartId == partId).Select(f => f.Disk.Name).AsEnumerable().Order());
    }

    [Fact]
    public void Same_part_cannot_be_twice_on_one_disk()
    {
        var (partId, diskId) = AddStoredPart();
        using var db = _db.New();
        db.Add(new StoredFile { CopyPartId = partId, DiskId = diskId, RelativePath = "other.mkv" });

        Rejected.OnSave(db, Rejected.Unique("Files.CopyPartId", "Files.DiskId"));
    }

    [Fact]
    public void Disk_name_is_unique()
    {
        AddStoredPart();
        using var db = _db.New();
        db.Add(Make.Disk("001"));

        Rejected.OnSave(db, Rejected.Unique("Disks.Name"));
    }

    [Fact]
    public void Audiobook_and_book_files_lie_on_one_disk()
    {
        var book = Make.Work(Make.Page(Book.KindKey, "Книга"));
        var audiobook = Make.Work(Make.Page(AudiobookModule.Audiobook, "Аудиокнига"));
        var disk = Make.Disk();
        _db.Save(
            Make.StoredFile(Make.Part(Make.Copy(book)), disk, @"Books\who.epub"),
            Make.StoredFile(Make.Part(Make.Copy(audiobook)), disk, @"Audiobooks\who.m4b"));

        using var check = _db.New();
        var onDisk = check.Files
            .Where(f => f.DiskId == disk.Id)
            .Select(f => f.CopyPart.Copy.Work.Kind)
            .AsEnumerable()
            .Order();

        Assert.Equal([AudiobookModule.Audiobook, Book.KindKey], onDisk);
    }

    public static TheoryData<string> NotWorks => new(CoreKinds.Person, CoreKinds.Genre, CoreKinds.Group);

    private Subject AddPage(string kind)
    {
        var page = Make.Page(kind, "Не произведение");
        _db.Save(page);
        return page;
    }

    [Theory]
    [MemberData(nameof(NotWorks))]
    public void Ef_cannot_make_a_work_of_a_page_that_is_not_one(string kind)
    {
        var id = AddPage(kind).Id;
        using var db = _db.New();
        db.Add(Make.Work(db.Subjects.Single(s => s.Id == id)));

        Rejected.OnSave(db, Rejected.ForeignKey);
    }

    [Theory]
    [MemberData(nameof(NotWorks))]
    public void Sql_cannot_make_a_work_of_a_page_that_is_not_one(string kind)
    {
        var id = AddPage(kind).Id;
        using var db = _db.New();
        const string insert = "INSERT INTO Works (SubjectId, Kind, IsWork, ReleaseYear) VALUES ({0}, {1}, {2}, 1980)";

        Rejected.OnSql(db, insert, Rejected.ForeignKey, id, kind, 1);
        Rejected.OnSql(db, insert, Rejected.Check("CK_Works_IsWork"), id, kind, 0);
    }

    [Theory]
    [MemberData(nameof(NotWorks))]
    public void Page_that_is_not_a_work_gets_no_copy_and_lies_in_no_file(string kind)
    {
        var id = AddPage(kind).Id;
        var film = AddWork("film", "Фильм");
        var part = Make.Part(new Copy { WorkId = film.SubjectId });
        _db.Save(part);

        using (var db = _db.New())
        {
            db.Add(new Copy { WorkId = id });
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        using (var db = _db.New())
        {
            db.Add(new PartContent { CopyPartId = part.Id, WorkId = id, Position = 1 });
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        using var sql = _db.New();
        Rejected.OnSql(sql, "INSERT INTO Copies (Id, WorkId) VALUES ({0}, {1})", Rejected.ForeignKey,
            Guid.CreateVersion7(), id);
        Rejected.OnSql(sql, "INSERT INTO PartContents (CopyPartId, WorkId, Position) VALUES ({0}, {1}, 1)",
            Rejected.ForeignKey, part.Id, id);
    }
}
