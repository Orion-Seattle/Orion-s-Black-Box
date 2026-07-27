using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Video;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Video;

public class VideoResolutionConfig : IEntityTypeConfiguration<VideoResolution>
{
    public void Configure(EntityTypeBuilder<VideoResolution> videoResolution)
    {
        videoResolution.HasKey(vr => vr.Id);

        videoResolution.Property(vr => vr.Title)
            .IsRequired()
            .HasMaxLength(100);

        videoResolution.HasIndex(vr => vr.Title)
            .IsUnique();

        videoResolution.HasQueryFilter(vr => !vr.IsDeleted);
    }
}
