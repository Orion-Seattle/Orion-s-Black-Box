using Microsoft.EntityFrameworkCore;
using OBB.Core.Interfaces;
using OBB.DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace OBB.DAL.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ObbDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ObbDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(params object[] keyValues)
    {
        return await _dbSet.FindAsync(keyValues);
    }

    public async Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false)
    {
        return trackChanges
            ? await _dbSet.ToListAsync()
            : await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression, bool trackChanges = false)
    {
        var query = _dbSet.Where(expression);

        return trackChanges
            ? await query.ToListAsync()
            : await query.AsNoTracking().ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }
}
