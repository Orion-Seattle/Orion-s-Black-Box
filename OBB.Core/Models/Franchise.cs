using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class Franchise : Base
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;

    public virtual ICollection<MovieFranchise> MovieFranchises { get; set; } = new List<MovieFranchise>();
}
