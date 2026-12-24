using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class WorkConfiguration : IEntityTypeConfiguration<Work>
{
    public void Configure(EntityTypeBuilder<Work> builder)
    {
        builder.HasKey(w => w.SubjectId);

        builder.HasOne(w => w.Subject)
            .WithOne()
            .HasForeignKey<Work>(w => new { w.SubjectId, w.Kind })
            .HasPrincipalKey<Subject>(s => new { s.Id, s.Kind })
            .OnDelete(DeleteBehavior.Cascade);

        // Вместе с IsWork: у страницы вида, который не произведение, не бывает копий и файлов.
        builder.HasOne<SubjectKind>()
            .WithMany()
            .HasForeignKey(w => new { w.Kind, w.IsWork })
            .HasPrincipalKey(k => new { k.Key, k.IsWork })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasTrashFilter(w => w.Subject.DeletedAt == null);
        builder.HasHistory(nameof(Work.SubjectId));

        builder.HasPartialDate(w => w.Released, "Release");
        builder.HasCheck(nameof(Work.IsWork), "\"IsWork\" = 1");
    }
}

internal sealed class CopyConfiguration : IEntityTypeConfiguration<Copy>
{
    public void Configure(EntityTypeBuilder<Copy> builder)
    {
        builder.HasOne(c => c.Work)
            .WithMany(w => w.Copies)
            .HasForeignKey(c => c.WorkId)
            .OnDelete(DeleteBehavior.Cascade);

        // ClientNoAction, а не Restrict: с Restrict EF сам обнулил бы PublisherId у загруженной копии.
        builder.HasOne(c => c.Publisher)
            .WithMany()
            .HasForeignKey(c => c.PublisherId)
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.HasTrashFilter(c => c.Work.Subject.DeletedAt == null);
        builder.HasHistory(nameof(Copy.WorkId));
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
        builder.HasRelativePathCheck(nameof(CopyPart.EntryPath));
        builder.HasCheck("EntryPathInFolder", "\"EntryPath\" IS NULL OR \"Layout\" = 'Folder'");
    }
}

internal sealed class PartContentConfiguration : IEntityTypeConfiguration<PartContent>
{
    public void Configure(EntityTypeBuilder<PartContent> builder)
    {
        builder.HasKey(c => new { c.CopyPartId, c.WorkId });

        builder.HasOne(c => c.CopyPart)
            .WithMany(p => p.Contents)
            .HasForeignKey(c => c.CopyPartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Work)
            .WithMany(w => w.ContainedIn)
            .HasForeignKey(c => c.WorkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasTrashFilter(c => c.Work.Subject.DeletedAt == null);
        builder.HasIndex(c => new { c.CopyPartId, c.Position }).IsUnique();
        builder.HasPositiveCheck(nameof(PartContent.Position));
    }
}

internal sealed class DiskConfiguration : IEntityTypeConfiguration<Disk>
{
    public void Configure(EntityTypeBuilder<Disk> builder)
    {
        builder.HasIndex(d => d.Name).IsUnique();
        builder.HasIndex(d => d.VolumeSerial).IsUnique();

        builder.HasNotBlankCheck(nameof(Disk.Name));
        builder.HasPositiveCheck(nameof(Disk.CapacityBytes));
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
