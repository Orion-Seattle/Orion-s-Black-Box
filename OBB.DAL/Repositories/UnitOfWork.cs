using OBB.Core.Interfaces;
using OBB.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ObbDbContext _context;

    private IMovieRepository? _movieRepository;

    public UnitOfWork(ObbDbContext context)
    {
        _context = context;
    }

    public IMovieRepository Movies => _movieRepository ??= new MovieRepository(_context);

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
