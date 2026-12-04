using Dome.Core.Abstractions;
using Dome.Core.Entities;
using Dome.Core.Models;
using Dome.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dome.Infrastructure.Presistence;

public class TodoItemRepository : GenericRepository<TodoItem>, ITodoItemRepository
{
    public TodoItemRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<TodoItem>> GetAllTodoItemsWithCategories(CancellationToken cancellationToken = default)
    {
        return _table.AsNoTracking().Include(i => i.Category).ToListAsync(cancellationToken);

        //var data =  _table.Join(_context.Categories,
        //    i => i.CategoryId,
        //    c => c.Id,
        //    (todoItem,category) => {
        //        todoItem.Category = category;

        //        return todoItem;
        //});
    }

    public async Task<Pagination<TodoItem>> GetAllWithPagination(PaginationDetiles detiles)
    {
        IQueryable<TodoItem> query = _table.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(detiles.Search))
        {
            string term = detiles.Search.Trim().ToUpper();

            query = query.Where(t => !string.IsNullOrWhiteSpace(t.NormalizedTitle) 
                                     && t.NormalizedTitle.Contains(term));
        }

        if (detiles.IsCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == detiles.IsCompleted.Value);

        var count = await query.CountAsync();

        query = detiles.Sort switch
        {
            "dueAsc" => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
            "dueDesc" => query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
            "title" => query.OrderBy(t => t.Title),
            "createAtAsc" => query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var data = await query
            .Skip((detiles.PageIndex - 1) * detiles.PageSize)
            .Take(detiles.PageSize)
            .ToListAsync();

        return new Pagination<TodoItem>(detiles.PageIndex, detiles.PageSize, count, data);
    }

    public async Task<TodoItem?> GetTodoItemByIdWithCategory(int id, CancellationToken cancellationToken = default)
    {
        return await _table.Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}