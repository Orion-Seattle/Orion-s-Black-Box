using OBB.Core.Models.BaseModel;
using OBB.Core.Models.Video;
using OBB.Core.Models.Audio;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class Movie : Base
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? OriginalTitle { get; set; }
    public string? Description { get; set; }
    public DateTime Release { get; set; }
    public int DurationMinutes { get; set; }
    public string RelativePath { get; set; } = null!;
    public long FileSizeBytes { get; set; }
    public string? PosterPath { get; set; }

    public int StorageDriveId { get; set; }
    public virtual StorageDrive StorageDrive { get; set; } = null!;

    public int? EditionId { get; set; }
    public virtual Edition? Edition { get; set; }

    public virtual TechSpec TechSpec { get; set; } = null!;

    public virtual ICollection<AudioTrack> AudioTracks { get; set; } = new List<AudioTrack>();
    public virtual ICollection<SubtitleTrack> SubtitleTracks { get; set; } = new List<SubtitleTrack>();
    public virtual ICollection<MovieCrew> CrewMembers { get; set; } = new List<MovieCrew>();
    public virtual ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    public virtual ICollection<MovieFranchise> MovieFranchises { get; set; } = new List<MovieFranchise>();

}
