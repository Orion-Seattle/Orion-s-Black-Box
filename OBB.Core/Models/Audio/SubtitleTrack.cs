using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Audio;

public class SubtitleTrack : Base
{
    public Guid Id { get; set; }

    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public int LanguageId { get; set; }
    public virtual Language Language { get; set; } = null!;

    public int SubtitleFormatId { get; set; }
    public virtual SubtitleFormat SubtitleFormat { get; set; } = null!;

    public bool IsForced { get; set; }
    public bool IsSdh { get; set; }
}
