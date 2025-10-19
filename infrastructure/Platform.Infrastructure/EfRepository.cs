using Microsoft.EntityFrameworkCore;

namespace Platform.Infrastructure;

internal class EfRepository<TAggregate>(DbContext dbContext) : IRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    private readonly DbSet<TAggregate> _dbSet = dbContext.Set<TAggregate>();

    public async Task<TAggregate?> FindAsync(Guid id)
    {
        var entity = _dbSet.Local.SingleOrDefault(x => x.Id == id) ??
                     await _dbSet.SingleOrDefaultAsync(x => x.Id == id);

        return entity;
    }

    public async Task AddAsync(TAggregate entity) => await _dbSet.AddAsync(entity);

    public Task UpdateAsync(TAggregate entity) => Task.CompletedTask;

    public Task DeleteAsync(TAggregate entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
}