using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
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
            Assert.Equal(22, check.Genres.Count());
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
        Assert.Equal(["film"], Query(db, "SELECT Key AS Value FROM ItemKinds"));
    }

    [Fact]
    public void All_expected_tables_exist()
    {
        string[] expected =
        [
            "Atmospheres", "AudioTracks", "CollectionNumbers", "Companions", "Copies", "CopyParts", "CreditRoles",
            "Credits", "Disks", "FileChecks", "Files", "Films", "FranchiseItems", "Franchises", "Genres", "Images",
            "ItemAtmospheres", "ItemGenres", "ItemKinds", "ItemLinks", "ItemTitles", "Items", "Languages",
            "LinkKinds", "People", "Publishers", "SubtitleTracks", "TicketCompanions", "Tickets", "Translators",
            "VideoParts"
        ];

        using var db = _db.New();
        var tables = Query(db,
            "SELECT name AS Value FROM sqlite_master WHERE type = 'table' " +
            "AND name NOT LIKE 'sqlite!_%' ESCAPE '!' AND name NOT LIKE '!_!_EF%' ESCAPE '!'");

        Assert.Equal(31, expected.Length);
        Assert.Equal(expected.Order(StringComparer.Ordinal), tables.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Film_row_cannot_be_attached_to_an_item_of_another_kind()
    {
        int itemId;
        using (var db = _db.New())
        {
            db.Add(new ItemKind { Key = "book", NameRu = "Книга", NameEn = "Book" });
            var item = Make.Item("book", "Вещь", "Thing");
            db.Add(item);
            db.SaveChanges();
            itemId = item.Id;
        }

        using var other = _db.New();
        other.Add(new Film { ItemId = itemId });

        Rejected.OnSave(other, Rejected.ForeignKey);
    }

    [Fact]
    public void Enums_are_stored_as_words()
    {
        using (var db = _db.New())
        {
            var film = Make.Film();
            db.AddRange(film, Make.Copy(film.Item, CopyClass.MasterGrade));
            db.SaveChanges();
        }

        using var check = _db.New();

        Assert.Equal(["MasterGrade"], Query(check, "SELECT Class AS Value FROM Copies"));
    }
}
