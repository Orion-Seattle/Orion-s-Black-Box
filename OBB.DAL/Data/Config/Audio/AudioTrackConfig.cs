using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class AudioTrackConfig : IEntityTypeConfiguration<AudioTrack>
{
    public void Configure(EntityTypeBuilder<AudioTrack> audioTrack)
    {
        audioTrack.HasKey(at => at.Id);

        audioTrack.HasOne(at => at.Movie)
            .WithMany(m => m.AudioTracks)
            .HasForeignKey(at => at.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        audioTrack.HasOne(at => at.Language)
            .WithMany(l => l.AudioTracks)
            .HasForeignKey(at => at.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        audioTrack.HasOne(at => at.Codec)
            .WithMany(c => c.AudioTracks)
            .HasForeignKey(at => at.CodecId)
            .OnDelete(DeleteBehavior.Restrict);

        audioTrack.HasOne(at => at.ChannelLayout)
            .WithMany(cl => cl.AudioTracks)
            .HasForeignKey(at => at.ChannelLayoutId)
            .OnDelete(DeleteBehavior.Restrict);

        audioTrack.HasOne(at => at.AudioType)
            .WithMany(atType => atType.AudioTracks)
            .HasForeignKey(at => at.AudioTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        audioTrack.HasQueryFilter(at => !at.IsDeleted);
    }
}
