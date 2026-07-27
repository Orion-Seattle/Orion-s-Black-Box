using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models.BaseModel;

public interface IBase
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}
