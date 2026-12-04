using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Demo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Infrastructure.Presistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly IServiceProvider _serviceProvider;

    public UnitOfWork(AppDbContext context, IServiceProvider serviceProvider)
    {
        _context = context;
        _serviceProvider = serviceProvider;
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public TRepo CustomRepository<TRepo>() where TRepo : IRepository
    {
        return _serviceProvider.GetRequiredService<TRepo>();
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
    {
        await using IDbContextTransaction tx = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await action();

            await tx.CommitAsync(cancellationToken);

        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        return _serviceProvider.GetRequiredService<IGenericRepository<T>>();
    }
}
