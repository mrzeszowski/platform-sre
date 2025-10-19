namespace Platform.Infrastructure;

public interface IRepository<TAggregate> where TAggregate : AggregateRoot
{
    Task<TAggregate?> FindAsync(Guid id);
    Task AddAsync(TAggregate entity);
    Task UpdateAsync(TAggregate entity);
    Task DeleteAsync(TAggregate entity);
}