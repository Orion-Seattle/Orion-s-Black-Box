using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Video;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Video;

public class TechSpecConfig : IEntityTypeConfiguration<TechSpec>
{
    public void Configure(EntityTypeBuilder<TechSpec> techSpec)
    {
        techSpec.HasKey(ts => ts.MovieId);

        techSpec.Property(ts => ts.VideoBitrateMbps)
            .HasColumnType("decimal(8,2)");

        techSpec.HasOne(ts => ts.Movie)
            .WithOne(m => m.TechSpec)
            .HasForeignKey<TechSpec>(ts => ts.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        techSpec.HasOne(ts => ts.VideoResolution)
            .WithMany(vr => vr.TechSpecs)
            .HasForeignKey(ts => ts.VideoResolutionId)
            .OnDelete(DeleteBehavior.Restrict);

        techSpec.HasOne(ts => ts.VideoCodec)
            .WithMany(vc => vc.TechSpecs)
            .HasForeignKey(ts => ts.VideoCodecId)
            .OnDelete(DeleteBehavior.Restrict);

        techSpec.HasQueryFilter(ts => !ts.IsDeleted);
    }
}
