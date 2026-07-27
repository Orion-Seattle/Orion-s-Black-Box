using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class AudioTypeConfig : IEntityTypeConfiguration<AudioType>
{
    public void Configure(EntityTypeBuilder<AudioType> type)
    {
        type.HasKey(at => at.Id);

        type.Property(at => at.Title)
            .IsRequired()
            .HasMaxLength(100);

        type.HasIndex(at => at.Title)
            .IsUnique();

        type.HasQueryFilter(at => !at.IsDeleted);
    }
}
