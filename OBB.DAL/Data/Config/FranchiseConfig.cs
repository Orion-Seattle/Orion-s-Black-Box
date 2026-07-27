using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class FranchiseConfig : IEntityTypeConfiguration<Franchise>
{
    public void Configure(EntityTypeBuilder<Franchise> franchise)
    {
        franchise.HasKey(f => f.Id);

        franchise.Property(f => f.Title)
            .IsRequired()
            .HasMaxLength(200);

        franchise.HasIndex(f => f.Title).IsUnique();

        franchise.HasQueryFilter(f => !f.IsDeleted);
    }
}