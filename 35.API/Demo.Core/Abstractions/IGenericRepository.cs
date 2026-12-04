namespace Demo.Core.Abstractions;

public interface IGenericRepository<T> : IRepository where T : BaseEntity
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<T?> GetById(int id, CancellationToken cancellationToken = default);

    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);

    Task<int> DeleteByIdAsync(int id, CancellationToken cancellationToken = default);

    // we need it untile we implement unit of work
    //Task<int> CommitAsync();
}