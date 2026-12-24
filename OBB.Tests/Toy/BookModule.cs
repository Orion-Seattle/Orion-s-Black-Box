using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.DAL;

namespace OBB.Tests.Toy;

internal sealed class Book
{
    public const string KindKey = "book";

    public Guid SubjectId { get; set; }
    public string Kind { get; private set; } = KindKey;
    public Subject Subject { get; set; } = null!;
    public int PageCount { get; set; }
}

internal sealed class BookModule : IArchiveModule
{
    public const string Author = "author";
    public const string Adaptation = "adaptation";

    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = Book.KindKey, NameRu = "Книга", NameEn = "Book", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = Author, NameRu = "Автор", NameEn = "Author",
            ReverseNameRu = "Написал книгу", ReverseNameEn = "Wrote the book"
        },
        new()
        {
            Key = Adaptation, NameRu = "По книге", NameEn = "Based on",
            ReverseNameRu = "Экранизировано", ReverseNameEn = "Adapted as"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        new() { LinkKind = Author, FromKind = Book.KindKey, ToKind = CoreKinds.Person },
        new() { LinkKind = Adaptation, FromKind = FilmKinds.Film, ToKind = Book.KindKey }
    ];

    public void Configure(ModelBuilder modelBuilder) =>
        modelBuilder.HasSubjectOfKind<Book>(Book.KindKey, b => b.Subject);
}
