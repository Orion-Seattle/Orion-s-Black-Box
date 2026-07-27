using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.BaseModel;

public class Base : IBase
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
