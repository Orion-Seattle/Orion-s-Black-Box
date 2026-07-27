using OBB.Core.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class Person : Base
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? PhotoPath { get; set; }
    public DateTime? BirthDate { get; set; }
    public DateTime? DeathDate { get; set; }

    public virtual ICollection<MovieCrew> CrewMembers { get; set; } = new List<MovieCrew>();
}
