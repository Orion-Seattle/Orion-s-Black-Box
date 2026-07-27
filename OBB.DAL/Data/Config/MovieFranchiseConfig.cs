using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class MovieFranchiseConfig : IEntityTypeConfiguration<MovieFranchise>
{
    public void Configure(EntityTypeBuilder<MovieFranchise> movieFranchise)
    {
        movieFranchise.HasKey(mf => new { mf.MovieId, mf.FranchiseId });

        movieFranchise.HasOne(mf => mf.Movie)
            .WithMany(m => m.MovieFranchises)
            .HasForeignKey(mf => mf.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        movieFranchise.HasOne(mf => mf.Franchise)
            .WithMany(f => f.MovieFranchises)
            .HasForeignKey(mf => mf.FranchiseId)
            .OnDelete(DeleteBehavior.Cascade);

        movieFranchise.HasQueryFilter(mf => !mf.IsDeleted);
    }
}
