using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Demo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Presistence;

public class TodoItemRepository : GenericRepository<TodoItem>, ITodoItemRepository
{
    public TodoItemRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<TodoItem>> GetTodoItemsWithCategories(CancellationToken cancellationToken = default)
    {
        // eagr loading
        return await _table.AsNoTracking().Include(i => i.Category).ToListAsync(cancellationToken);
        //return await _table.AsNoTracking().Join()
    }

    public async Task<TodoItem?> GetTodoItemWithCategory(int id, CancellationToken cancellationToken = default)
    {
        return await _table.AsNoTracking().Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}