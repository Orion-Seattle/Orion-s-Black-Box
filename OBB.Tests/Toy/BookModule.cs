using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.DAL;
using OBB.DAL.Modules.Films;
using OBB.DAL.Modules.Video;

namespace OBB.Tests.Toy;

internal sealed class Book
{
    public const string KindKey = "book";

    public int ItemId { get; set; }
    public string Kind { get; private set; } = KindKey;
    public Item Item { get; set; } = null!;
    public int PageCount { get; set; }
    public string? Isbn { get; set; }
}

/// <summary>Игрушечный модуль: проверяет, что новый вид вещи добавляется без правки ядра.</summary>
internal sealed class BookModule : IArchiveModule
{
    public IReadOnlyCollection<ItemKind> ItemKinds =>
    [
        new() { Key = Book.KindKey, NameRu = "Книга", NameEn = "Book" }
    ];

    public IReadOnlyCollection<CreditRole> CreditRoles =>
    [
        new() { Key = "author", NameRu = "Автор", NameEn = "Author" },
        // Тот же ключ, что и у фильмов: должна остаться одна строка.
        new() { Key = "composer", NameRu = "Композитор книги", NameEn = "Book composer" }
    ];

    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.HasItemOfKind<Book>(Book.KindKey, b => b.Item);
    }
}

internal sealed class BookDbContext(DbContextOptions<BookDbContext> options) : ObbDbContext(options)
{
    protected override IReadOnlyList<IArchiveModule> Modules =>
        [new VideoModule(), new FilmsModule(), new BookModule()];

    public DbSet<Book> Books => Set<Book>();
}
