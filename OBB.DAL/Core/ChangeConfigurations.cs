using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class ChangeConfiguration : IEntityTypeConfiguration<Change>
{
    public void Configure(EntityTypeBuilder<Change> builder)
    {
        builder.HasIndex(c => new { c.SubjectId, c.ChangedAt });
        builder.HasIndex(c => new { c.OtherSubjectId, c.ChangedAt });
        builder.HasIndex(c => c.ChangedAt);
        builder.HasNotBlankCheck(nameof(Change.TableName));
    }
}

internal sealed class ChangeFieldConfiguration : IEntityTypeConfiguration<ChangeField>
{
    public void Configure(EntityTypeBuilder<ChangeField> builder)
    {
        builder.HasKey(f => new { f.ChangeId, f.Name });

        builder.HasOne(f => f.Change)
            .WithMany(c => c.Fields)
            .HasForeignKey(f => f.ChangeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasNotBlankCheck(nameof(ChangeField.Name));
        builder.HasCheck("Differs", "\"OldValue\" IS NOT \"NewValue\"");
    }
}
