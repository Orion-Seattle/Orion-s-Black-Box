using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class StorageDrive : Base
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string RootPath { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
