using OBB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Interfaces;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<Movie?> GetMovieWithDetailsAsync(Guid id, bool trackChanges = false);

    Task<IEnumerable<Movie>> GetAllMoviesForCatalogAsync(bool trackChanges = false);
}
