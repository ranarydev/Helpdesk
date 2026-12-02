using Helpdesk.Application.Abstractions.Persistence;

namespace Helpdesk.Infrastructure.Persistence;

public sealed class UnitOfWork(HelpdeskDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
