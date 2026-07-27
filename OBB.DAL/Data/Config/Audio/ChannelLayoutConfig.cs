using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data.Config.Audio;

public class ChannelLayoutConfig : IEntityTypeConfiguration<ChannelLayout>
{
    public void Configure(EntityTypeBuilder<ChannelLayout> chanel)
    {
        chanel.HasKey(cl => cl.Id);

        chanel.Property(cl => cl.Title)
            .IsRequired()
            .HasMaxLength(50);

        chanel.HasIndex(cl => cl.Title)
            .IsUnique();

        chanel.HasQueryFilter(cl => !cl.IsDeleted);
    }
}
