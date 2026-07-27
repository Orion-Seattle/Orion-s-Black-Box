using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using OBB.Core.Models.Video;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Video;

public class VideoCodecConfig : IEntityTypeConfiguration<VideoCodec>
{
    public void Configure(EntityTypeBuilder<VideoCodec> videoCodec)
    {
        videoCodec.HasKey(vc => vc.Id);

        videoCodec.Property(vc => vc.Title)
            .IsRequired()
            .HasMaxLength(100);

        videoCodec.HasIndex(vc => vc.Title)
            .IsUnique();

        videoCodec.HasQueryFilter(vc => !vc.IsDeleted);
    }
}
