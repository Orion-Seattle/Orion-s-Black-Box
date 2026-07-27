using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Video;

public class TechSpec : Base
{
    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public int VideoResolutionId { get; set; }
    public virtual VideoResolution VideoResolution { get; set; } = null!;

    public int VideoCodecId { get; set; }
    public virtual VideoCodecLookup VideoCodec { get; set; } = null!;

    public decimal VideoBitrateMbps { get; set; }
    public HdrFormat HdrFormat { get; set; }
}

[Flags]
public enum HdrFormat
{
    None = 0,
    HDR10 = 1,
    HDR10Plus = 2,
    DolbyVision = 4,
    HLG = 8
}
