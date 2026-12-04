namespace Demo.Core.Abstractions;

public interface ITodoItemRepository : IGenericRepository<TodoItem>
{
    Task<IReadOnlyList<TodoItem>> GetTodoItemsWithCategories(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetTodoItemWithCategory(int id, CancellationToken cancellationToken = default);
}