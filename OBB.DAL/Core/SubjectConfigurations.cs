using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class SubjectKindConfiguration : IEntityTypeConfiguration<SubjectKind>
{
    public void Configure(EntityTypeBuilder<SubjectKind> builder)
    {
        builder.HasKey(k => k.Key);
        // Цель внешнего ключа произведений.
        builder.HasAlternateKey(k => new { k.Key, k.IsWork });
        builder.HasNotBlankCheck(nameof(SubjectKind.NameRu), nameof(SubjectKind.NameEn));
    }
}

internal sealed class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        // Цель составных внешних ключей связей, людей и произведений.
        builder.HasAlternateKey(s => new { s.Id, s.Kind });

        builder.HasOne<SubjectKind>()
            .WithMany()
            .HasForeignKey(s => s.Kind)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => s.Kind);
        builder.HasTrashFilter(s => s.DeletedAt == null);
        builder.HasHistory(nameof(Subject.Id));

        builder.Navigation(s => s.Titles)
            .HasField("_titles")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class TitleConfiguration : IEntityTypeConfiguration<Title>
{
    public void Configure(EntityTypeBuilder<Title> builder)
    {
        builder.HasOne(t => t.Subject)
            .WithMany(s => s.Titles)
            .HasForeignKey(t => t.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.SubjectId, t.Position }).IsUnique();
        builder.HasIndex(t => new { t.SubjectId, t.Text }).IsUnique();
        builder.HasIndex(t => t.SubjectId, "IX_Titles_SubjectId_Russian").IsUnique().HasFilter("\"IsRussian\" = 1");
        builder.HasIndex(t => t.SubjectId, "IX_Titles_SubjectId_Original").IsUnique().HasFilter("\"IsOriginal\" = 1");
        builder.HasIndex(t => t.Text);

        builder.HasTrashFilter(t => t.Subject.DeletedAt == null);
        builder.HasHistory(nameof(Title.SubjectId));

        builder.HasPositiveCheck(nameof(Title.Position));
        builder.HasNotBlankCheck(nameof(Title.Text));
    }
}

internal sealed class ImageConfiguration : IEntityTypeConfiguration<Image>
{
    public void Configure(EntityTypeBuilder<Image> builder)
    {
        builder.HasOne(i => i.Subject)
            .WithMany(s => s.Images)
            .HasForeignKey(i => i.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.RelativePath).IsUnique();
        // Обычный индекс объявлен явно: иначе EF сочтёт частичный достаточным для внешнего ключа.
        builder.HasIndex(i => i.SubjectId);
        builder.HasIndex(i => i.SubjectId, "IX_Images_SubjectId_Main").IsUnique().HasFilter("\"IsMain\" = 1");

        builder.HasTrashFilter(i => i.Subject.DeletedAt == null);
        builder.HasHistory(nameof(Image.SubjectId));

        builder.HasRelativePathCheck(nameof(Image.RelativePath));
    }
}

internal sealed class ImpressionConfiguration : IEntityTypeConfiguration<Impression>
{
    public void Configure(EntityTypeBuilder<Impression> builder)
    {
        builder.HasOne(i => i.Subject)
            .WithMany(s => s.Impressions)
            .HasForeignKey(i => i.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.SubjectId);
        builder.HasTrashFilter(i => i.Subject.DeletedAt == null);
        builder.HasHistory(nameof(Impression.SubjectId));

        builder.HasNotBlankCheck(nameof(Impression.Text));
    }
}
