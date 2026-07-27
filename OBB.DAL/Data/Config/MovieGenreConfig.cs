using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class MovieGenreConfig : IEntityTypeConfiguration<MovieGenre>
{
    public void Configure(EntityTypeBuilder<MovieGenre> movieGenre)
    {
        movieGenre.HasKey(mg => new { mg.MovieId, mg.GenreId });

        movieGenre.HasOne(mg => mg.Movie)
            .WithMany(m => m.MovieGenres)
            .HasForeignKey(mg => mg.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        movieGenre.HasOne(mg => mg.Genre)
            .WithMany(g => g.MovieGenres)
            .HasForeignKey(mg => mg.GenreId)
            .OnDelete(DeleteBehavior.Cascade);

        movieGenre.HasQueryFilter(mg => !mg.IsDeleted);
    }
}
