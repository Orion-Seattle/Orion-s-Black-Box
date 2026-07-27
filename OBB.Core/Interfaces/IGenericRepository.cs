using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace OBB.Core.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(params object[] keyValues);
    Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression, bool trackChanges = false);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);
}
