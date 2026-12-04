using Dome.Core.Abstractions;
using Dome.Core.Entities;
using Dome.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dome.Infrastructure.Presistence;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _table;

    public GenericRepository(AppDbContext context)
    {
        _context = context;

        _table = _context.Set<T>();
    }

    public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        //if(typeof(T)== typeof(Category))
        //{
        //    return await _context.Categories.ToListAsync() as List<T> ?? new();
        //}
        //else if(typeof(T) == typeof(TodoItem))
        //{
        //    return await _context.TodoItems.ToListAsync() as List<T> ?? new();
        //}

        return await _table.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _table.FindAsync([id], cancellationToken: cancellationToken);
    }

    public void Add(T entity)
    {
        _table.Add(entity);
    }

    public void Update(T entity)
    {
        _table.Update(entity);
    }

    public void Delete(T entity)
    {
        _table.Remove(entity);
    }
}