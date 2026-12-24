using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.DAL;
using OBB.DAL.Modules.Films;
using OBB.DAL.Modules.Video;

namespace OBB.Tests.Toy;

internal sealed class ToyDbContext(DbContextOptions<ToyDbContext> options) : ObbDbContext(options)
{
    protected override IReadOnlyList<IArchiveModule> Modules =>
    [
        new VideoModule(), new FilmsModule(), new SeriesModule(), new BookModule(),
        new AudiobookModule(), new MusicModule(), new GameModule()
    ];

    public DbSet<Book> Books => Set<Book>();
    public DbSet<GameCopy> GameCopies => Set<GameCopy>();
}

/// <summary>Свежая база со всеми модулями. У игрушечных модулей нет миграций, поэтому EnsureCreated.</summary>
internal sealed class ToyDb : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public ToyDb()
    {
        _connection.Open();
        using var db = New();
        db.Database.EnsureCreated();
    }

    public ToyDbContext New() =>
        new(new DbContextOptionsBuilder<ToyDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();

    public void Save(params object[] entities)
    {
        using var db = New();
        db.AddRange(entities);
        db.SaveChanges();
    }

    // Переходы для прогулок по архиву: каждый шаг читает базу заново.

    public Subject Find(string title, string kind)
    {
        using var db = New();
        return db.Subjects.Include(s => s.Titles)
            .Single(s => s.Kind == kind && s.Titles.Any(t => t.Text == title));
    }

    /// <summary>Куда ведут связи этого вида с этой страницы, по порядку.</summary>
    public List<Subject> Follow(Subject from, string linkKind)
    {
        using var db = New();
        return db.Links.Include(l => l.To).ThenInclude(s => s.Titles)
            .Where(l => l.FromId == from.Id && l.Kind == linkKind)
            .OrderBy(l => l.Position)
            .AsEnumerable()
            .Select(l => l.To)
            .ToList();
    }

    /// <summary>Откуда ведут связи этого вида на эту страницу.</summary>
    public List<Subject> Back(Subject to, string linkKind)
    {
        using var db = New();
        return db.Links.Include(l => l.From).ThenInclude(s => s.Titles)
            .Where(l => l.ToId == to.Id && l.Kind == linkKind)
            .AsEnumerable()
            .Select(l => l.From)
            .ToList();
    }
}
