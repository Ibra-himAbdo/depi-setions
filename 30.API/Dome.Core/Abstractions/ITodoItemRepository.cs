using Dome.Core.Entities;
using Dome.Core.Models;

namespace Dome.Core.Abstractions;

public interface ITodoItemRepository : IGenericRepository<TodoItem>
{
    Task<List<TodoItem>> GetAllTodoItemsWithCategories(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetTodoItemByIdWithCategory(int id, CancellationToken cancellationToken = default);
    Task<Pagination<TodoItem>> GetAllWithPagination(PaginationDetiles detiles);
}
