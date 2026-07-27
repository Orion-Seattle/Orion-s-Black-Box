using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class MovieCrewConfig : IEntityTypeConfiguration<MovieCrew>
{
    public void Configure(EntityTypeBuilder<MovieCrew> movieCrew)
    {
        movieCrew.HasKey(mc => new { mc.MovieId, mc.PersonId, mc.Role });

        movieCrew.HasOne(mc => mc.Person)
            .WithMany(p => p.CrewMembers)
            .HasForeignKey(mc => mc.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        movieCrew.HasOne(mc => mc.Movie)
            .WithMany(m => m.CrewMembers)
            .HasForeignKey(mc => mc.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        movieCrew.HasQueryFilter(mc => !mc.IsDeleted);
    }
}
