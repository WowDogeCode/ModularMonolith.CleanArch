namespace Common.Application.Abstraction
{
    public interface IGenericRepository<T> where T : class
    {
        Task AddAsync(T entity, CancellationToken cancellationToken);
        Task UpdateAsync(T entity, CancellationToken cancellationToken);
        Task DeleteAsync(int entityId, CancellationToken cancellationToken);
        Task<T?> GetByIdAsync(int entityId, CancellationToken cancellationToken);
        Task<T?> GetByIdAsNoTrackingAsync(int entityId, CancellationToken cancellationToken);
    }
}