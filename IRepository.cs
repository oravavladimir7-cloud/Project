namespace RepairDesk.Application.Abstractions;

public interface IRepository<T>
{
    Task<T?> GetAsync(Guid id, CancellationToken ct = default);
    Task<List<T>> ListAsync(CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Remove(T entity);
}
