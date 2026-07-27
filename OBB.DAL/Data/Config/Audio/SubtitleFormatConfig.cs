using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class SubtitleFormatConfig : IEntityTypeConfiguration<SubtitleFormat>
{
    public void Configure(EntityTypeBuilder<SubtitleFormat> format)
    {
        format.HasKey(sf => sf.Id);

        format.Property(sf => sf.Title)
            .IsRequired()
            .HasMaxLength(50);

        format.HasIndex(sf => sf.Title)
            .IsUnique();

        format.HasQueryFilter(f => !f.IsDeleted);
    }
}
