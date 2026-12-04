using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Demo.Core.Models;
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

    public async Task<Pagination<TodoItem>> GetWithPagination(PaginationDetiles detiles)
    {
        int pageIndex = Math.Max(1, detiles.PageIndex);
        int pageSize = detiles.PageSize <= 0 ? 10 : Math.Min(detiles.PageSize, 1000);

        IQueryable<TodoItem> query = _table.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(detiles.Search))
        {
            string term = detiles.Search.Trim().ToUpperInvariant();

            query = query.Where(t => t.NoramlizedTitle != null && t.NoramlizedTitle.Contains(term));
        }

        int count = await query.CountAsync(); // db items' count

        IOrderedQueryable<TodoItem> orderedQuery = detiles.Sort switch
        {
            "dueAsc" => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
            "dueDesc" => query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
            "title" => query.OrderBy(t => t.NoramlizedTitle),
            "createAsc" => query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };


        List<TodoItem> data = await orderedQuery
            .ThenBy(t => t.Id)
            .Skip(pageSize * (pageIndex - 1))
            .Take(pageSize)
            .ToListAsync();

        return new Pagination<TodoItem>(pageIndex, pageSize, count, data);
    }
}
