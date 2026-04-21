using System.Linq.Expressions;
using Library.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    protected readonly DataContext _context;
    protected RepositoryBase(DataContext context)
    {
        _context = context;
    }
    public IQueryable<T> FindAll(bool trackChanges)
    {
        if (!trackChanges)
            return _context.Set<T>().AsNoTracking();
        return _context.Set<T>();            
    }
    public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges)
    {
        if (!trackChanges)
            return _context.Set<T>().Where(expression).AsNoTracking();
        return _context.Set<T>().Where(expression);
    }
    public void Create(T entity)
    {
        _context.Set<T>().Add(entity);
    }
    public void Remove(T entity)
    {
        _context.Set<T>().Remove(entity);
    }
    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }
}
