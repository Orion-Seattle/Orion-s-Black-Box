using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class MovieFranchise : Base
{
    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public int FranchiseId { get; set; }
    public virtual Franchise Franchise { get; set; } = null!;
}
