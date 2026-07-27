using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class SubtitleTrackConfig : IEntityTypeConfiguration<SubtitleTrack>
{
    public void Configure(EntityTypeBuilder<SubtitleTrack> track)
    {
        track.HasKey(st => st.Id);

        track.HasOne(st => st.Movie)
            .WithMany(m => m.SubtitleTracks)
            .HasForeignKey(st => st.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        track.HasOne(st => st.Language)
            .WithMany(l => l.SubtitleTracks)
            .HasForeignKey(st => st.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        track.HasOne(st => st.SubtitleFormat)
            .WithMany(sf => sf.SubtitleTracks)
            .HasForeignKey(st => st.SubtitleFormatId)
            .OnDelete(DeleteBehavior.Restrict);

        track.HasQueryFilter(st => !st.IsDeleted);
    }
}
