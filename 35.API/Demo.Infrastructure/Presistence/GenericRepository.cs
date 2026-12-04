using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Demo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Presistence;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<TEntity> _table;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<TEntity>();
    }
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _table.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetById(int id, CancellationToken cancellationToken = default)
    {
        // we need it untile we implement unit of wor
        //return await _table.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return await _table.FindAsync([id], cancellationToken: cancellationToken);
    }

    public void Add(TEntity entity)
    {
        _table.Add(entity);
    }

    public void Update(TEntity entity)
    {
        _table.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        _table.Remove(entity);
    }

    public async Task<int> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _table.Where(d => d.Id == id).ExecuteDeleteAsync(cancellationToken);
    }

    // we need it untile we implement unit of work
    //public async Task<int> CommitAsync()
    //{
    //    return await _context.SaveChangesAsync();
    //}
}
