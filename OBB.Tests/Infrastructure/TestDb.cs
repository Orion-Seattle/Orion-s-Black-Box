using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OBB.DAL;

namespace OBB.Tests.Infrastructure;

/// <summary>Свежая база в памяти, построенная настоящей миграцией. Живёт, пока открыто соединение.</summary>
internal sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public TestDb()
    {
        _connection.Open();
        using var db = New();
        db.Database.Migrate();
    }

    public ObbDbContext New() =>
        new(new DbContextOptionsBuilder<ObbDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
