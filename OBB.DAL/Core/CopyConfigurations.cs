using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.HasIndex(p => p.Name).IsUnique();
        builder.HasNotBlankCheck(nameof(Publisher.Name));
    }
}

internal sealed class CopyConfiguration : IEntityTypeConfiguration<Copy>
{
    public void Configure(EntityTypeBuilder<Copy> builder)
    {
        // Цель составного внешнего ключа билета.
        builder.HasAlternateKey(c => new { c.Id, c.ItemId });

        builder.HasOne(c => c.Item)
            .WithMany(i => i.Copies)
            .HasForeignKey(c => c.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Publisher)
            .WithMany()
            .HasForeignKey(c => c.PublisherId)
            .OnDelete(DeleteBehavior.ClientNoAction);
    }
}

internal sealed class CopyPartConfiguration : IEntityTypeConfiguration<CopyPart>
{
    public void Configure(EntityTypeBuilder<CopyPart> builder)
    {
        builder.HasOne(p => p.Copy)
            .WithMany(c => c.Parts)
            .HasForeignKey(p => p.CopyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.CopyId, p.Position }).IsUnique();
        builder.HasIndex(p => p.Sha256);

        builder.HasPositiveCheck(nameof(CopyPart.Position), nameof(CopyPart.SizeBytes));
        builder.HasSha256Check(nameof(CopyPart.Sha256));
    }
}

internal sealed class DiskConfiguration : IEntityTypeConfiguration<Disk>
{
    public void Configure(EntityTypeBuilder<Disk> builder)
    {
        builder.HasIndex(d => new { d.Number, d.Twin }).IsUnique();
        builder.HasIndex(d => d.VolumeSerial).IsUnique();

        builder.HasPositiveCheck(nameof(Disk.Number), nameof(Disk.CapacityBytes));
        builder.HasCheck(nameof(Disk.Twin), "\"Twin\" GLOB '[A-Z]'");
    }
}

internal sealed class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
{
    public void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        builder.HasOne(f => f.CopyPart)
            .WithMany(p => p.Files)
            .HasForeignKey(f => f.CopyPartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.Disk)
            .WithMany(d => d.Files)
            .HasForeignKey(f => f.DiskId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => new { f.DiskId, f.RelativePath }).IsUnique();
        builder.HasIndex(f => new { f.CopyPartId, f.DiskId }).IsUnique();

        builder.HasRelativePathCheck(nameof(StoredFile.RelativePath));
    }
}

internal sealed class FileCheckConfiguration : IEntityTypeConfiguration<FileCheck>
{
    public void Configure(EntityTypeBuilder<FileCheck> builder)
    {
        builder.HasOne(c => c.File)
            .WithMany(f => f.Checks)
            .HasForeignKey(c => c.FileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.FileId, c.CheckedAt });

        builder.HasSha256Check(nameof(FileCheck.ActualSha256));
        builder.HasCheck("MismatchHasSha256", "\"Result\" <> 'Mismatch' OR \"ActualSha256\" IS NOT NULL");
    }
}
