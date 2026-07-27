using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.Video;

public class VideoCodecLookup : Base
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;

    public virtual ICollection<TechSpec> TechSpecs { get; set; } = new List<TechSpec>();
}
