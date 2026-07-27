using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Audio;

public class Language: Base
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Code { get; set; } = null!;

    public virtual ICollection<AudioTrack> AudioTracks { get; set; } = new List<AudioTrack>();
    public virtual ICollection<SubtitleTrack> SubtitleTracks { get; set; } = new List<SubtitleTrack>();
}
