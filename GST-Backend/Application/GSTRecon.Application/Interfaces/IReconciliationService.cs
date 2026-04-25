using GSTRecon.Application.DTOs;

namespace GSTRecon.Application.Interfaces;

public interface IReconciliationService
{
    Task<ReconciliationSummaryDto> GetSummaryAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ReconciliationInvoiceDto>> GetInvoicesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<Guid> QueueUploadAsync(UploadReconciliationRequestDto request, CancellationToken cancellationToken);
    Task<QueueUploadInvoicesResponseDto> QueueUploadInvoicesAsync(QueueUploadInvoicesRequestDto request, CancellationToken cancellationToken);
    Task<PagedResultDto<ReconciliationInvoiceDto>> GetResultsAsync(ReconciliationResultQueryDto query, CancellationToken cancellationToken);
    Task<DashboardSummaryMetricsDto> GetDashboardSummaryAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
    Task<SessionResponse> CreateSessionAsync(CreateSessionRequest request, CancellationToken cancellationToken);
}
