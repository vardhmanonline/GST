using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Services;

public sealed class ReconciliationService : IReconciliationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReconciliationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReconciliationSummaryDto> GetSummaryAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var skip = (pageNumber - 1) * pageSize;
        var invoices = await _unitOfWork.ReconciliationRepository.GetInvoicesAsync(skip, pageSize, cancellationToken);

        var matched = invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.Matched);
        var mismatched = invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.Mismatched);
        var missingInPortal = invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.MissingInPortal);
        var missingInBooks = invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.MissingInBooks);
        var eligibleItc = invoices.Where(i => i.IsItcEligible).Sum(i => i.TaxAmount);

        return new ReconciliationSummaryDto(
            TotalInvoices: await _unitOfWork.ReconciliationRepository.CountAsync(cancellationToken),
            MatchedCount: matched,
            MismatchedCount: mismatched,
            MissingInPortalCount: missingInPortal,
            MissingInBooksCount: missingInBooks,
            ItcEligibleAmount: eligibleItc
        );
    }

    public async Task<IReadOnlyCollection<ReconciliationInvoiceDto>> GetInvoicesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var skip = (pageNumber - 1) * pageSize;
        var invoices = await _unitOfWork.ReconciliationRepository.GetInvoicesAsync(skip, pageSize, cancellationToken);

        return invoices
            .Select(invoice => new ReconciliationInvoiceDto(
                invoice.Id,
                invoice.Gstin,
                invoice.InvoiceNumber,
                invoice.InvoiceDate,
                invoice.TotalAmount,
                invoice.TaxAmount,
                invoice.ReconciliationStatus,
                invoice.IsItcEligible))
            .ToArray();
    }

    public Task<Guid> QueueUploadAsync(UploadReconciliationRequestDto request, CancellationToken cancellationToken)
    {
        // Actual file ingestion should run via Hangfire job with durable storage.
        var trackingId = Guid.NewGuid();
        return Task.FromResult(trackingId);
    }
}
