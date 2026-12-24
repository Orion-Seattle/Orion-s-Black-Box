using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class SchemaTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private static List<string> Query(DbContext db, string sql) =>
        db.Database.SqlQueryRaw<string>(sql).ToList();

    [Fact]
    public void Migration_builds_a_database_from_an_empty_file()
    {
        var path = Path.Combine(Path.GetTempPath(), $"obb-test-{Guid.NewGuid():N}.db");
        File.Create(path).Dispose();
        try
        {
            // Без пула файл освобождается сразу после закрытия контекста.
            var options = new DbContextOptionsBuilder<ObbDbContext>()
                .UseSqlite($"Data Source={path};Pooling=False").Options;
            using (var db = new ObbDbContext(options))
                db.Database.Migrate();

            using var check = new ObbDbContext(options);
            Assert.Empty(check.Database.GetPendingMigrations());
            Assert.NotEmpty(check.Database.GetAppliedMigrations());
            Assert.Equal(7, check.SubjectKinds.Count());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Model_has_no_changes_missing_from_migrations()
    {
        using var db = _db.New();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public void Foreign_keys_are_enforced()
    {
        using var db = _db.New();

        Assert.Equal([1L], db.Database.SqlQueryRaw<long>("SELECT foreign_keys AS Value FROM pragma_foreign_keys").ToList());
    }

    [Fact]
    public void Seed_has_no_broken_foreign_keys()
    {
        using var db = _db.New();

        Assert.Empty(Query(db, "SELECT \"table\" AS Value FROM pragma_foreign_key_check"));
    }

    [Fact]
    public void Film_is_the_only_work_kind()
    {
        using var db = _db.New();

        Assert.Equal(["film"], db.SubjectKinds.Where(k => k.IsWork).Select(k => k.Key));
    }

    [Fact]
    public void All_expected_tables_exist()
    {
        string[] expected =
        [
            "SubjectKinds", "Subjects", "Titles", "Images", "LinkKinds", "LinkRules", "Links", "People", "Languages",
            "Works", "Copies", "CopyParts", "PartContents", "Disks", "Files", "FileChecks", "Impressions",
            "CastRoles", "VideoParts", "AudioTracks", "SubtitleTracks", "Changes", "ChangeFields"
        ];

        using var db = _db.New();
        var tables = Query(db,
            "SELECT name AS Value FROM sqlite_master WHERE type = 'table' " +
            "AND name NOT LIKE 'sqlite!_%' ESCAPE '!' AND name NOT LIKE '!_!_EF%' ESCAPE '!'");

        Assert.Equal(23, expected.Length);
        Assert.Equal(expected.Order(StringComparer.Ordinal), tables.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_seeded_link_kind_has_a_rule()
    {
        using var db = _db.New();
        var kinds = db.LinkKinds.Where(k => !k.IsCustom).Select(k => k.Key).ToList();
        var ruled = db.LinkRules.Select(r => r.LinkKind).Distinct().ToList();

        Assert.NotEmpty(kinds);
        Assert.Empty(kinds.Except(ruled));
    }

    [Fact]
    public void Genre_and_atmosphere_are_allowed_for_every_other_kind()
    {
        using var db = _db.New();
        var kinds = db.SubjectKinds.Select(k => k.Key).AsEnumerable()
            .Where(k => k is not (CoreKinds.Genre or CoreKinds.Atmosphere))
            .Order()
            .ToList();

        foreach (var label in new[] { CoreKinds.Genre, CoreKinds.Atmosphere })
        {
            Assert.Equal(kinds,
                db.LinkRules.Where(r => r.LinkKind == label && r.ToKind == label)
                    .Select(r => r.FromKind).AsEnumerable().Order());
        }
    }

    [Fact]
    public void Enums_are_stored_as_words()
    {
        using (var db = _db.New())
        {
            var work = Make.Work(Make.Film());
            var part = Make.Part(Make.Copy(work, CopyClass.MasterGrade));
            db.AddRange(
                new Image { Subject = work.Subject, RelativePath = "a.jpg", Kind = ImageKind.Poster },
                new AudioTrack
                {
                    VideoPart = new VideoPart
                    {
                        CopyPart = part, Width = 1920, Height = 1080, DurationSeconds = 1, Codec = VideoCodec.Hevc
                    },
                    Position = 1, Codec = AudioCodec.TrueHd, Channels = "7.1"
                });
            db.SaveChanges();
        }

        using var check = _db.New();

        Assert.Equal(["MasterGrade"], Query(check, "SELECT Class AS Value FROM Copies"));
        Assert.Equal(["File"], Query(check, "SELECT Layout AS Value FROM CopyParts"));
        Assert.Equal(["Poster"], Query(check, "SELECT Kind AS Value FROM Images"));
        Assert.Equal(["Hevc"], Query(check, "SELECT Codec AS Value FROM VideoParts"));
        Assert.Equal(["TrueHd"], Query(check, "SELECT Codec AS Value FROM AudioTracks"));
    }
}
