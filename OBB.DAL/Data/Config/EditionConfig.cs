using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class EditionConfig : IEntityTypeConfiguration<Edition>
{
    public void Configure(EntityTypeBuilder<Edition> edition)
    {
        edition.HasKey(e => e.Id);

        edition.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(100);

        edition.HasIndex(e => e.Title)
            .IsUnique();

        edition.HasQueryFilter(e => !e.IsDeleted);
    }
}
