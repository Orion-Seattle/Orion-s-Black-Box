using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMovieRepository Movies { get; }

    Task<int> SaveAsync();
}
