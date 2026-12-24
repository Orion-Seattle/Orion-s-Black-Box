using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasIndex(p => p.NameRu);
        builder.HasIndex(p => p.NameOriginal);

        builder.HasCheck("Name", "\"NameRu\" IS NOT NULL OR \"NameOriginal\" IS NOT NULL");
        builder.HasNotBlankCheck(nameof(Person.NameRu), nameof(Person.NameOriginal));
    }
}

internal sealed class CreditRoleConfiguration : IEntityTypeConfiguration<CreditRole>
{
    public void Configure(EntityTypeBuilder<CreditRole> builder)
    {
        builder.HasKey(r => r.Key);
        builder.HasNotBlankCheck(nameof(CreditRole.NameRu), nameof(CreditRole.NameEn));
    }
}

internal sealed class CreditConfiguration : IEntityTypeConfiguration<Credit>
{
    public void Configure(EntityTypeBuilder<Credit> builder)
    {
        builder.HasOne(c => c.Item)
            .WithMany(i => i.Credits)
            .HasForeignKey(c => c.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Person)
            .WithMany(p => p.Credits)
            .HasForeignKey(c => c.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CreditRole>()
            .WithMany()
            .HasForeignKey(c => c.Role)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.ItemId, c.PersonId, c.Role }).IsUnique();
        builder.HasIndex(c => new { c.ItemId, c.Role, c.Position }).IsUnique();

        builder.HasPositiveCheck(nameof(Credit.Position));
    }
}

internal sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.HasIndex(g => g.NameRu).IsUnique();
        builder.HasIndex(g => g.NameEn).IsUnique();
        builder.HasNotBlankCheck(nameof(Genre.NameRu), nameof(Genre.NameEn));
    }
}

internal sealed class ItemGenreConfiguration : IEntityTypeConfiguration<ItemGenre>
{
    public void Configure(EntityTypeBuilder<ItemGenre> builder)
    {
        builder.HasKey(g => new { g.ItemId, g.GenreId });

        builder.HasOne(g => g.Item)
            .WithMany(i => i.Genres)
            .HasForeignKey(g => g.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(g => g.Genre)
            .WithMany(g => g.Items)
            .HasForeignKey(g => g.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.ItemId, g.Position }).IsUnique();
        builder.HasPositiveCheck(nameof(ItemGenre.Position));
    }
}

internal sealed class FranchiseConfiguration : IEntityTypeConfiguration<Franchise>
{
    public void Configure(EntityTypeBuilder<Franchise> builder)
    {
        builder.HasIndex(f => f.NameRu).IsUnique();
        builder.HasNotBlankCheck(nameof(Franchise.NameRu), nameof(Franchise.NameOriginal));
    }
}

internal sealed class FranchiseItemConfiguration : IEntityTypeConfiguration<FranchiseItem>
{
    public void Configure(EntityTypeBuilder<FranchiseItem> builder)
    {
        builder.HasKey(f => new { f.FranchiseId, f.ItemId });

        builder.HasOne(f => f.Franchise)
            .WithMany(f => f.Items)
            .HasForeignKey(f => f.FranchiseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.Item)
            .WithMany(i => i.Franchises)
            .HasForeignKey(f => f.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => new { f.FranchiseId, f.Position }).IsUnique();
        builder.HasPositiveCheck(nameof(FranchiseItem.Position));
    }
}

internal sealed class AtmosphereConfiguration : IEntityTypeConfiguration<Atmosphere>
{
    public void Configure(EntityTypeBuilder<Atmosphere> builder)
    {
        builder.HasIndex(a => a.NameRu).IsUnique();
        builder.HasIndex(a => a.NameEn).IsUnique();
        builder.HasNotBlankCheck(nameof(Atmosphere.NameRu), nameof(Atmosphere.NameEn));
    }
}

internal sealed class ItemAtmosphereConfiguration : IEntityTypeConfiguration<ItemAtmosphere>
{
    public void Configure(EntityTypeBuilder<ItemAtmosphere> builder)
    {
        builder.HasKey(a => new { a.ItemId, a.AtmosphereId });

        builder.HasOne(a => a.Item)
            .WithMany(i => i.Atmospheres)
            .HasForeignKey(a => a.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Atmosphere)
            .WithMany(a => a.Items)
            .HasForeignKey(a => a.AtmosphereId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasCheck(nameof(ItemAtmosphere.Strength), "\"Strength\" BETWEEN 1 AND 5");
    }
}

internal sealed class LinkKindConfiguration : IEntityTypeConfiguration<LinkKind>
{
    public void Configure(EntityTypeBuilder<LinkKind> builder)
    {
        builder.HasKey(k => k.Key);
        builder.HasNotBlankCheck(
            nameof(LinkKind.NameRu), nameof(LinkKind.NameEn),
            nameof(LinkKind.ReverseNameRu), nameof(LinkKind.ReverseNameEn));
    }
}

internal sealed class ItemLinkConfiguration : IEntityTypeConfiguration<ItemLink>
{
    public void Configure(EntityTypeBuilder<ItemLink> builder)
    {
        builder.HasOne(l => l.FromItem)
            .WithMany(i => i.LinksFrom)
            .HasForeignKey(l => l.FromItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.ToItem)
            .WithMany(i => i.LinksTo)
            .HasForeignKey(l => l.ToItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<LinkKind>()
            .WithMany()
            .HasForeignKey(l => l.Kind)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => new { l.FromItemId, l.ToItemId, l.Kind }).IsUnique();
        builder.HasCheck("NotSelf", "\"FromItemId\" <> \"ToItemId\"");
    }
}

internal sealed class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.HasKey(l => l.Code);
        builder.HasCheck(nameof(Language.Code), "\"Code\" GLOB '[a-z][a-z][a-z]'");
        builder.HasNotBlankCheck(nameof(Language.NameRu), nameof(Language.NameEn));
    }
}
