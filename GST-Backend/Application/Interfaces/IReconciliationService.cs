using GSTRecon.Application.DTOs;

namespace GSTRecon.Application.Interfaces;

public interface IReconciliationService
{
    Task<ReconciliationSummaryDto> GetSummaryAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ReconciliationInvoiceDto>> GetInvoicesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<Guid> QueueUploadAsync(UploadReconciliationRequestDto request, CancellationToken cancellationToken);
}
