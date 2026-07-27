using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public enum CrewRole
{
    Director = 0,
    Actor = 1,
    Writer = 2,
    Composer = 4,
    Producer = 5
}

public class MovieCrew : Base
{
    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public CrewRole Role { get; set; }
}
