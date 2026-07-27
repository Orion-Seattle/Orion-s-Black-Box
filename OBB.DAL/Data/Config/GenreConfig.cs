using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class GenreConfig : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> genre)
    {
        genre.HasKey(g => g.Id);

        genre.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(100);

        genre.HasIndex(g => g.Title).IsUnique();

        genre.HasQueryFilter(g => !g.IsDeleted);
    }
}
