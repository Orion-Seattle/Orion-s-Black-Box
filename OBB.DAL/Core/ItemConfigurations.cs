using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class ItemKindConfiguration : IEntityTypeConfiguration<ItemKind>
{
    public void Configure(EntityTypeBuilder<ItemKind> builder)
    {
        builder.HasKey(k => k.Key);
        builder.HasNotBlankCheck(nameof(ItemKind.NameRu), nameof(ItemKind.NameEn));
    }
}

internal sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        // Цель составного внешнего ключа таблиц модулей.
        builder.HasAlternateKey(i => new { i.Id, i.Kind });

        builder.HasOne<ItemKind>()
            .WithMany()
            .HasForeignKey(i => i.Kind)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasPartialDate(i => i.Released, "Release");

        builder.Navigation(i => i.Titles)
            .HasField("_titles")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class CollectionNumberConfiguration : IEntityTypeConfiguration<CollectionNumber>
{
    public void Configure(EntityTypeBuilder<CollectionNumber> builder)
    {
        // AUTOINCREMENT: выданный номер не повторяется.
        builder.HasKey(n => n.Number);
        builder.Property(n => n.Number).ValueGeneratedOnAdd();
        builder.HasPositiveCheck(nameof(CollectionNumber.Number));

        builder.HasOne(n => n.Item)
            .WithOne(i => i.CollectionNumber)
            .HasForeignKey<CollectionNumber>(n => n.ItemId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ItemTitleConfiguration : IEntityTypeConfiguration<ItemTitle>
{
    public void Configure(EntityTypeBuilder<ItemTitle> builder)
    {
        builder.HasOne(t => t.Item)
            .WithMany(i => i.Titles)
            .HasForeignKey(t => t.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.ItemId, t.Position }).IsUnique();
        builder.HasIndex(t => new { t.ItemId, t.Text }).IsUnique();
        builder.HasIndex(t => t.ItemId, "IX_ItemTitles_ItemId_Russian").IsUnique().HasFilter("\"IsRussian\" = 1");
        builder.HasIndex(t => t.ItemId, "IX_ItemTitles_ItemId_Original").IsUnique().HasFilter("\"IsOriginal\" = 1");
        builder.HasIndex(t => t.Text);

        builder.HasPositiveCheck(nameof(ItemTitle.Position));
        builder.HasNotBlankCheck(nameof(ItemTitle.Text));
    }
}

internal sealed class ImageConfiguration : IEntityTypeConfiguration<Image>
{
    public void Configure(EntityTypeBuilder<Image> builder)
    {
        builder.HasOne(i => i.Item)
            .WithMany(i => i.Images)
            .HasForeignKey(i => i.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.RelativePath).IsUnique();
        // Обычный индекс объявлен явно: иначе EF сочтёт частичный достаточным для внешнего ключа.
        builder.HasIndex(i => i.ItemId);
        builder.HasIndex(i => i.ItemId, "IX_Images_ItemId_Main").IsUnique().HasFilter("\"IsMain\" = 1");

        builder.HasRelativePathCheck(nameof(Image.RelativePath));
    }
}
