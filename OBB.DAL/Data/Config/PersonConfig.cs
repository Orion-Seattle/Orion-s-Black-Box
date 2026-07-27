using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config;

public class PersonConfig : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> person)
    {
        person.HasKey(p => p.Id);

        person.Property(P => P.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        person.Property(P => P.LastName)
            .IsRequired()
            .HasMaxLength(50);

        person.Property(p => p.PhotoPath)
            .HasMaxLength(500);

        person.HasIndex(p => new { p.FirstName, p.LastName });

        person.HasQueryFilter(p => !p.IsDeleted);
    }
}
