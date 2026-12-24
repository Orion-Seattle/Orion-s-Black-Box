using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace OBB.Tests.Infrastructure;

/// <summary>Проверяет, что отказало именно ожидаемое ограничение: сообщение SQLite сравнивается целиком.</summary>
internal static class Rejected
{
    // SQLite не называет нарушенный внешний ключ, поэтому сценарий должен оставлять только один возможный.
    public const string ForeignKey = "FOREIGN KEY constraint failed";

    public static string Check(string name) => $"CHECK constraint failed: {name}";

    public static string Unique(params string[] columns) => $"UNIQUE constraint failed: {string.Join(", ", columns)}";

    public static void OnSave(DbContext db, string constraint)
    {
        var error = Assert.Throws<DbUpdateException>(() => db.SaveChanges());
        AssertMessage(Assert.IsType<SqliteException>(error.InnerException), constraint);
    }

    public static void OnSql(DbContext db, string sql, string constraint, params object[] args) =>
        AssertMessage(Assert.Throws<SqliteException>(() => db.Database.ExecuteSqlRaw(sql, args)), constraint);

    private static void AssertMessage(SqliteException error, string constraint) =>
        Assert.Equal($"SQLite Error 19: '{constraint}'.", error.Message);
}
