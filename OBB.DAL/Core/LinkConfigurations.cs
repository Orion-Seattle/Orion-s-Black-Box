using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class LinkKindConfiguration : IEntityTypeConfiguration<LinkKind>
{
    public void Configure(EntityTypeBuilder<LinkKind> builder)
    {
        builder.HasKey(k => k.Key);
        builder.HasNotBlankCheck(
            nameof(LinkKind.NameRu), nameof(LinkKind.NameEn),
            nameof(LinkKind.ReverseNameRu), nameof(LinkKind.ReverseNameEn));

        // Английские названия необязательны только у видов, созданных владельцем.
        builder.HasCheck("NameEnRequired", "\"IsCustom\" = 1 OR \"NameEn\" IS NOT NULL");
        builder.HasCheck("ReverseNameEnHasRu", "\"ReverseNameEn\" IS NULL OR \"ReverseNameRu\" IS NOT NULL");
        builder.HasCheck("ReverseNameEnRequired",
            "\"IsCustom\" = 1 OR \"ReverseNameRu\" IS NULL OR \"ReverseNameEn\" IS NOT NULL");
    }
}

internal sealed class LinkRuleConfiguration : IEntityTypeConfiguration<LinkRule>
{
    public void Configure(EntityTypeBuilder<LinkRule> builder)
    {
        builder.HasKey(r => new { r.LinkKind, r.FromKind, r.ToKind });

        builder.HasOne<LinkKind>()
            .WithMany()
            .HasForeignKey(r => r.LinkKind)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<SubjectKind>()
            .WithMany()
            .HasForeignKey(r => r.FromKind)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SubjectKind>()
            .WithMany()
            .HasForeignKey(r => r.ToKind)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LinkConfiguration : IEntityTypeConfiguration<Link>
{
    public void Configure(EntityTypeBuilder<Link> builder)
    {
        // Цель составного внешнего ключа таблиц модулей, уточняющих связь.
        builder.HasAlternateKey(l => new { l.Id, l.Kind });

        builder.HasOne(l => l.From)
            .WithMany(s => s.LinksFrom)
            .HasForeignKey(l => new { l.FromId, l.FromKind })
            .HasPrincipalKey(s => new { s.Id, s.Kind })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.To)
            .WithMany(s => s.LinksTo)
            .HasForeignKey(l => new { l.ToId, l.ToKind })
            .HasPrincipalKey(s => new { s.Id, s.Kind })
            .OnDelete(DeleteBehavior.Cascade);

        // Связь, не разрешённую правилами, записать нельзя.
        builder.HasOne<LinkRule>()
            .WithMany()
            .HasForeignKey(l => new { l.Kind, l.FromKind, l.ToKind })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => new { l.FromId, l.ToId, l.Kind }).IsUnique();
        builder.HasIndex(l => new { l.FromId, l.Kind, l.Position }).IsUnique();

        // Связь видна, только пока видны обе страницы.
        builder.HasTrashFilter(l => l.From.DeletedAt == null && l.To.DeletedAt == null);
        builder.HasHistory(nameof(Link.FromId), nameof(Link.ToId));

        builder.HasPartialDate(l => l.Started, "Started");
        builder.HasPartialDate(l => l.Ended, "Ended");

        builder.HasCheck("NotSelf", "\"FromId\" <> \"ToId\"");
        builder.HasPositiveCheck(nameof(Link.Position));
        builder.HasCheck(nameof(Link.Strength), "\"Strength\" BETWEEN 1 AND 5");
    }
}
