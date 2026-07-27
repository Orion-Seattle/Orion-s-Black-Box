using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class LanguageConfig : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> language)
    {
        language.HasKey(l => l.Id);

        language.Property(l => l.Title)
            .IsRequired()
            .HasMaxLength(100);

        language.HasIndex(l => l.Title)
            .IsUnique();

        language.Property(l => l.Code)
            .IsRequired()
            .HasMaxLength(10);

        language.HasIndex(l => l.Code)
            .IsUnique();

        language.HasQueryFilter(l => !l.IsDeleted);
    }
}
