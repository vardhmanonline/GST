using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Services;

public sealed class ReconciliationService : IReconciliationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobScheduler _backgroundJobScheduler;

    public ReconciliationService(IUnitOfWork unitOfWork, IBackgroundJobScheduler backgroundJobScheduler)
    {
        _unitOfWork = unitOfWork;
        _backgroundJobScheduler = backgroundJobScheduler;
    }

    public async Task<ReconciliationSummaryDto> GetSummaryAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var skip = (pageNumber - 1) * pageSize;
        var invoices = await _unitOfWork.ReconciliationRepository.GetInvoicesAsync(skip, pageSize, cancellationToken);

        return new ReconciliationSummaryDto(
            TotalInvoices: await _unitOfWork.ReconciliationRepository.CountAsync(cancellationToken),
            MatchedCount: invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.Matched),
            MismatchedCount: invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.Mismatched),
            MissingInPortalCount: invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.MissingInPortal),
            MissingInBooksCount: invoices.Count(i => i.ReconciliationStatus == ReconciliationStatus.MissingInBooks),
            ItcEligibleAmount: invoices.Where(i => i.IsItcEligible).Sum(i => i.TaxAmount)
        );
    }

    public async Task<IReadOnlyCollection<ReconciliationInvoiceDto>> GetInvoicesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var skip = (pageNumber - 1) * pageSize;
        var invoices = await _unitOfWork.ReconciliationRepository.GetInvoicesAsync(skip, pageSize, cancellationToken);

        return invoices
            .Select(i => new ReconciliationInvoiceDto(
                i.Id,
                i.Gstin,
                i.InvoiceNumber,
                i.InvoiceDate,
                i.TotalAmount,
                i.TaxAmount,
                i.ReconciliationStatus,
                i.IsItcEligible))
            .ToArray();
    }

    public Task<Guid> QueueUploadAsync(UploadReconciliationRequestDto request, CancellationToken cancellationToken)
    {
        var trackingId = Guid.NewGuid();
        return Task.FromResult(trackingId);
    }

    public async Task<QueueUploadInvoicesResponseDto> QueueUploadInvoicesAsync(
        QueueUploadInvoicesRequestDto request,
        CancellationToken cancellationToken)
    {
        var uploadBatchId = await _unitOfWork.ReconciliationRepository.CreateUploadBatchAsync(
            request.FileName,
            request.SourceType,
            request.UploadedBy,
            request.Invoices.Count,
            cancellationToken);

        var utcNow = DateTime.UtcNow;
        var invoices = request.Invoices.Select(x =>
        {
            var totalAmount = x.TaxableValue + x.TaxAmount;
            var isPortalRecord = request.SourceType == InvoiceSourceType.Gstr2A;

            return new GstInvoice
            {
                Id = Guid.NewGuid(),
                UploadBatchId = uploadBatchId,
                Gstin = x.Gstin,
                VendorName = x.Gstin,
                InvoiceNumber = x.InvoiceNumber,
                InvoiceDate = x.Date,
                TaxableValue = x.TaxableValue,
                TotalAmount = totalAmount,
                TaxAmount = x.TaxAmount,
                SourceType = request.SourceType,
                IsPortalRecord = isPortalRecord,
                IsItcEligible = x.TaxAmount > 0,
                ReconciliationStatus = ReconciliationStatus.Unprocessed,
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow,
                CreatedBy = request.UploadedBy,
                UpdatedBy = request.UploadedBy
            };
        }).ToArray();

        await _unitOfWork.ReconciliationRepository.AddInvoicesAsync(invoices, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _backgroundJobScheduler.EnqueueReconciliationProcessing(uploadBatchId);

        return new QueueUploadInvoicesResponseDto(uploadBatchId, "Upload queued for reconciliation processing.");
    }

    public async Task<PagedResultDto<ReconciliationInvoiceDto>> GetResultsAsync(ReconciliationResultQueryDto query, CancellationToken cancellationToken)
    {
        var page = await _unitOfWork.ReconciliationRepository.GetResultsAsync(query, cancellationToken);
        var items = page.Items.Select(i => new ReconciliationInvoiceDto(
            i.Id,
            i.Gstin,
            i.InvoiceNumber,
            i.InvoiceDate,
            i.TotalAmount,
            i.TaxAmount,
            i.ReconciliationStatus,
            i.IsItcEligible)).ToArray();

        return new PagedResultDto<ReconciliationInvoiceDto>(page.PageNumber, page.PageSize, page.TotalCount, items);
    }

    public Task<DashboardSummaryMetricsDto> GetDashboardSummaryAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
    {
        return _unitOfWork.ReconciliationRepository.GetDashboardSummaryAsync(fromDate, toDate, cancellationToken);
    }

    public async Task<SessionResponse> CreateSessionAsync(CreateSessionRequest request, CancellationToken cancellationToken)
    {
        // Basic validation
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.ClientName)) errors.Add("ClientName is required.");
        if (string.IsNullOrWhiteSpace(request.Gstin)) errors.Add("GSTIN is required.");
        if (string.IsNullOrWhiteSpace(request.FinancialYear)) errors.Add("FinancialYear is required.");
        if (string.IsNullOrWhiteSpace(request.ReturnType)) errors.Add("ReturnType is required.");

        if (!string.IsNullOrWhiteSpace(request.Gstin))
        {
            var gstin = request.Gstin.Trim();
            if (gstin.Length != 15 || !gstin.All(char.IsLetterOrDigit))
            {
                errors.Add("GSTIN must be 15 alphanumeric characters.");
            }
        }

        if (errors.Any())
        {
            throw new ArgumentException(string.Join(" ", errors));
        }

        var utcNow = DateTime.UtcNow;
        var session = new ReconciliationSession
        {
            Id = Guid.NewGuid(),
            ClientName = request.ClientName.Trim(),
            Gstin = request.Gstin.Trim(),
            Pan = string.IsNullOrWhiteSpace(request.Pan) ? null : request.Pan.Trim(),
            FinancialYear = request.FinancialYear.Trim(),
            ReturnType = request.ReturnType.Trim(),
            Status = ReconciliationSessionStatus.Created,
            CreatedDate = utcNow,
            UpdatedDate = utcNow
        };

        if (_unitOfWork is null)
        {
            throw new InvalidOperationException("UnitOfWork is not available.");
        }

        await _unitOfWork.ReconciliationRepository.AddSessionAsync(session, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new SessionResponse(session.Id, session.Status.ToString(), session.CreatedDate);
    }
}
