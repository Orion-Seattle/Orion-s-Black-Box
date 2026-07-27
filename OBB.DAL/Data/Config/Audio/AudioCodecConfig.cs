using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class AudioCodecConfig : IEntityTypeConfiguration<AudioCodec>
{
    public void Configure(EntityTypeBuilder<AudioCodec> audioCodec)
    {
        audioCodec.HasKey(ac => ac.Id);

        audioCodec.Property(ac => ac.Title)
            .IsRequired()
            .HasMaxLength(100);

        audioCodec.HasIndex(ac => ac.Title)
            .IsUnique();

        audioCodec.HasQueryFilter(ac => !ac.IsDeleted);
    }
}
