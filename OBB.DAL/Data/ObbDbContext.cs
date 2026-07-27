using Microsoft.EntityFrameworkCore;
using OBB.Core.Models;
using OBB.Core.Models.Audio;
using OBB.Core.Models.Video;
using OBB.DAL.Data.Interceptors;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace OBB.DAL.Data;

public class ObbDbContext : DbContext
{
    public DbSet<Movie> Movies { get; set; } = null!;
    public DbSet<StorageDrive> StorageDrives { get; set; } = null!;
    public DbSet<Edition> Editions { get; set; } = null!;
    public DbSet<Person> Persons { get; set; } = null!;
    public DbSet<MovieCrew> MovieCrews { get; set; } = null!;
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<MovieGenre> MovieGenres { get; set; } = null!;
    public DbSet<Franchise> Franchises { get; set; } = null!;
    public DbSet<MovieFranchise> MovieFranchises { get; set; } = null!;
    public DbSet<TechSpec> TechSpecs { get; set; } = null!;
    public DbSet<VideoResolution> VideoResolutions { get; set; } = null!;
    public DbSet<VideoCodec> VideoCodecs { get; set; } = null!;
    public DbSet<AudioTrack> AudioTracks { get; set; } = null!;
    public DbSet<AudioCodec> AudioCodecs { get; set; } = null!;
    public DbSet<AudioType> AudioTypes { get; set; } = null!;
    public DbSet<ChannelLayout> ChannelLayouts { get; set; } = null!;
    public DbSet<Language> Languages { get; set; } = null!;
    public DbSet<SubtitleTrack> SubtitleTracks { get; set; } = null!;
    public DbSet<SubtitleFormat> SubtitleFormats { get; set; } = null!;

    public ObbDbContext(DbContextOptions<ObbDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.AddInterceptors(new Audit());
    }

}
