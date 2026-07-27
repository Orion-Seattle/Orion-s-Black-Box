using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Audio;

public class AudioTrack : Base
{
    public Guid Id { get; set; }

    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public int LanguageId { get; set; }
    public virtual Language Language { get; set; } = null!;

    public int? AudioTypeId { get; set; } 
    public virtual AudioType? AudioType { get; set; }

    public int CodecId { get; set; }
    public virtual AudioCodec Codec { get; set; } = null!;

    public int ChannelLayoutId { get; set; }
    public virtual ChannelLayout ChannelLayout { get; set; } = null!;

    public int? BitrateKbps { get; set; }
}
