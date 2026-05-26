using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Data;
using PRN232.LAB1.Repositories.Interfaces;

namespace PRN232.LAB1.Repositories.Repositories;

public sealed class EfRepository<TEntity>(LmsDbContext dbContext) : IRepository<TEntity>
    where TEntity : class
{
    private readonly DbSet<TEntity> _dbSet = dbContext.Set<TEntity>();

    public IQueryable<TEntity> Query()
    {
        return _dbSet;
    }

    public ValueTask<TEntity?> FindAsync(object key, CancellationToken cancellationToken = default)
    {
        return _dbSet.FindAsync([key], cancellationToken);
    }

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return _dbSet.AddAsync(entity, cancellationToken).AsTask();
    }

    public void Remove(TEntity entity)
    {
        _dbSet.Remove(entity);
    }
}
