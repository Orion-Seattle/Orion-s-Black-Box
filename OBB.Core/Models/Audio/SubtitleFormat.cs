using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Audio;

public class SubtitleFormat : Base
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;

    public virtual ICollection<SubtitleTrack> SubtitleTracks { get; set; } = new List<SubtitleTrack>();
}
