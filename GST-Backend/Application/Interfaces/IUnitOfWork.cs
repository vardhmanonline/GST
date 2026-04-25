namespace GSTRecon.Application.Interfaces;

public interface IUnitOfWork
{
    IReconciliationRepository ReconciliationRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
