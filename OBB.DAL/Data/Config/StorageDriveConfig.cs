using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class StorageDriveConfig : IEntityTypeConfiguration<StorageDrive>
{
    public void Configure(EntityTypeBuilder<StorageDrive> storageDrive)
    {
        storageDrive.HasKey(sd => sd.Id);

        storageDrive.Property(sd => sd.Title)
            .IsRequired()
            .HasMaxLength(100);

        storageDrive.Property(sd => sd.RootPath)
            .IsRequired()
            .HasMaxLength(255);

        storageDrive.HasIndex(sd => sd.RootPath)
            .IsUnique();

        storageDrive.HasQueryFilter(sd => !sd.IsDeleted);
    }
}
