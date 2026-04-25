using GSTRecon.Application.DTOs;
using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Interfaces;

public interface IReconciliationRepository
{
    Task<IReadOnlyCollection<GstInvoice>> GetInvoicesAsync(int skip, int take, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<PagedResultDto<GstInvoice>> GetResultsAsync(ReconciliationResultQueryDto query, CancellationToken cancellationToken);
    Task<DashboardSummaryMetricsDto> GetDashboardSummaryAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken);
    Task<Guid> CreateUploadBatchAsync(string fileName, InvoiceSourceType sourceType, string uploadedBy, int totalRows, CancellationToken cancellationToken);
    Task AddInvoicesAsync(IReadOnlyCollection<GstInvoice> invoices, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<GstInvoice>> GetBatchInvoicesAsync(Guid uploadBatchId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<GstInvoice>> GetCounterpartyInvoicesAsync(
        InvoiceSourceType sourceType,
        IReadOnlyCollection<(string Gstin, string InvoiceNumber)> keys,
        CancellationToken cancellationToken);
    Task UpdateBatchStatusAsync(Guid uploadBatchId, UploadBatchStatus status, string? errorMessage, CancellationToken cancellationToken);
    Task AddSessionAsync(ReconciliationSession session, CancellationToken cancellationToken);
}
