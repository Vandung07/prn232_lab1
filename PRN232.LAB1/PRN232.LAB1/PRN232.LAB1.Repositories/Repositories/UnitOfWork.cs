using PRN232.LAB1.Repositories.Data;
using PRN232.LAB1.Repositories.Interfaces;

namespace PRN232.LAB1.Repositories.Repositories;

public sealed class UnitOfWork(LmsDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
