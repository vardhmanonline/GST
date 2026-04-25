using GSTRecon.Application.Interfaces;
using GSTRecon.Infrastructure.Repositories;

namespace GSTRecon.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    private readonly Lazy<IReconciliationRepository> _reconciliationRepository;

    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
        _reconciliationRepository = new Lazy<IReconciliationRepository>(() => new ReconciliationRepository(dbContext));
    }

    public IReconciliationRepository ReconciliationRepository => _reconciliationRepository.Value;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
