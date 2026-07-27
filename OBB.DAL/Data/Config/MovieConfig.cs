using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using OBB.Core.Models.Video;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class MovieConfig : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> movie)
    {
        movie.HasKey(m => m.Id);

        movie.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        movie.Property(m => m.OriginalTitle)
            .HasMaxLength(200);

        movie.Property(m => m.Description)
            .HasMaxLength(500);

        movie.Property(m => m.RelativePath)
            .IsRequired()
            .HasMaxLength(500);

        movie.Property(m => m.PosterPath)
            .HasMaxLength(200);

        movie.HasIndex(m => m.RelativePath)
            .IsUnique();

        movie.HasIndex(m => m.Title);

        movie.HasOne(m => m.StorageDrive)
            .WithMany(sd => sd.Movies)
            .HasForeignKey(m => m.StorageDriveId)
            .OnDelete(DeleteBehavior.Restrict);

        movie.HasOne(m => m.Edition)
            .WithMany(e => e.Movies)
            .HasForeignKey(m => m.EditionId)
            .OnDelete(DeleteBehavior.SetNull);

        movie.HasOne(m => m.TechSpec)
            .WithOne(ts => ts.Movie)
            .HasForeignKey<TechSpec>(ts => ts.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        movie.HasQueryFilter(m => !m.IsDeleted);
    }
}
