using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Models;

public class MovieGenre : 
{
    public Guid MovieId { get; set; }
    public virtual Movie Movie { get; set; } = null!;

    public int GenreId { get; set; }
    public virtual Genre Genre { get; set; } = null!;
}
