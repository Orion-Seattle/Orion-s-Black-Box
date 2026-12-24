using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.DAL;

namespace OBB.Tests.Toy;

/// <summary>То, что есть только у копии игры.</summary>
internal sealed class GameCopy
{
    public Guid CopyId { get; set; }
    public Copy Copy { get; set; } = null!;
    public string Platform { get; set; } = null!;
}

internal sealed class GameModule : IArchiveModule
{
    public const string Game = "game";
    public const string Developer = "developer";

    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = Game, NameRu = "Игра", NameEn = "Game", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = Developer, NameRu = "Разработчик", NameEn = "Developer",
            ReverseNameRu = "Разработал", ReverseNameEn = "Developed"
        },
        // Та же связь, что у книг: в базе должна остаться одна строка.
        new()
        {
            Key = BookModule.Adaptation, NameRu = "По книге", NameEn = "Based on",
            ReverseNameRu = "Экранизировано", ReverseNameEn = "Adapted as"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        new() { LinkKind = Developer, FromKind = Game, ToKind = CoreKinds.Company },
        new() { LinkKind = BookModule.Adaptation, FromKind = Game, ToKind = Book.KindKey }
    ];

    public void Configure(ModelBuilder modelBuilder)
    {
        var copy = modelBuilder.Entity<GameCopy>();
        copy.HasKey(g => g.CopyId);
        copy.HasOne(g => g.Copy)
            .WithOne()
            .HasForeignKey<GameCopy>(g => g.CopyId)
            .OnDelete(DeleteBehavior.Cascade);
        copy.HasNotBlankCheck(nameof(GameCopy.Platform));
    }
}
