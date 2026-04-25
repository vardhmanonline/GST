using GSTRecon.Domain.Entities;

namespace GSTRecon.Application.Interfaces;

public interface IReconciliationRepository
{
    Task<IReadOnlyCollection<GstInvoice>> GetInvoicesAsync(int skip, int take, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
}
