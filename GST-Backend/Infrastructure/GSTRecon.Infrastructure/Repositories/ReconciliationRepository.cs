using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;
using GSTRecon.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GSTRecon.Infrastructure.Repositories;

public sealed class ReconciliationRepository : IReconciliationRepository
{
    private readonly AppDbContext _dbContext;

    public ReconciliationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<GstInvoice>> GetInvoicesAsync(int skip, int take, CancellationToken cancellationToken)
    {
        return await _dbContext.GstInvoices
            .AsNoTracking()
            .OrderByDescending(x => x.InvoiceDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return _dbContext.GstInvoices.CountAsync(cancellationToken);
    }

    public async Task<PagedResultDto<GstInvoice>> GetResultsAsync(ReconciliationResultQueryDto query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 500);

        var invoicesQuery = _dbContext.GstInvoices.AsNoTracking().AsQueryable();

        if (query.Status.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(x => x.ReconciliationStatus == query.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Vendor))
        {
            var vendor = query.Vendor.Trim();
            invoicesQuery = invoicesQuery.Where(x => x.VendorName.Contains(vendor));
        }

        if (query.FromDate.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(x => x.InvoiceDate >= query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(x => x.InvoiceDate <= query.ToDate.Value);
        }

        invoicesQuery = ApplySorting(invoicesQuery, query.SortBy, query.SortDirection);

        var totalCount = await invoicesQuery.CountAsync(cancellationToken);
        var items = await invoicesQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResultDto<GstInvoice>(pageNumber, pageSize, totalCount, items);
    }

    public async Task<DashboardSummaryMetricsDto> GetDashboardSummaryAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
    {
        var query = _dbContext.GstInvoices.AsNoTracking().AsQueryable();
        if (fromDate.HasValue)
        {
            query = query.Where(x => x.InvoiceDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x => x.InvoiceDate <= toDate.Value);
        }

        var grouped = await query
            .GroupBy(_ => 1)
            .Select(g => new DashboardSummaryMetricsDto(
                g.Count(),
                g.Count(x => x.ReconciliationStatus == ReconciliationStatus.Matched),
                g.Count(x => x.ReconciliationStatus == ReconciliationStatus.Partial),
                g.Count(x => x.ReconciliationStatus == ReconciliationStatus.MissingInGST),
                g.Count(x => x.ReconciliationStatus == ReconciliationStatus.MissingInBooks),
                g.Sum(x => x.TaxAmount),
                g.Sum(x => x.TaxableValue),
                g.Where(x => x.IsItcEligible).Sum(x => x.TaxAmount)))
            .FirstOrDefaultAsync(cancellationToken);

        return grouped ?? new DashboardSummaryMetricsDto(0, 0, 0, 0, 0, 0m, 0m, 0m);
    }

    public async Task<Guid> CreateUploadBatchAsync(string fileName, InvoiceSourceType sourceType, string uploadedBy, int totalRows, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;
        var batch = new GstUploadBatch
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            SourceType = sourceType,
            Status = UploadBatchStatus.Queued,
            TotalRows = totalRows,
            UploadedAtUtc = utcNow,
            CreatedAtUtc = utcNow,
            UpdatedAtUtc = utcNow,
            CreatedBy = uploadedBy,
            UpdatedBy = uploadedBy
        };

        await _dbContext.GstUploadBatches.AddAsync(batch, cancellationToken);
        return batch.Id;
    }

    public Task AddInvoicesAsync(IReadOnlyCollection<GstInvoice> invoices, CancellationToken cancellationToken)
    {
        return _dbContext.GstInvoices.AddRangeAsync(invoices, cancellationToken);
    }

    public async Task<IReadOnlyCollection<GstInvoice>> GetBatchInvoicesAsync(Guid uploadBatchId, CancellationToken cancellationToken)
    {
        return await _dbContext.GstInvoices
            .Where(x => x.UploadBatchId == uploadBatchId)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<GstInvoice>> GetCounterpartyInvoicesAsync(
        InvoiceSourceType sourceType,
        IReadOnlyCollection<(string Gstin, string InvoiceNumber)> keys,
        CancellationToken cancellationToken)
    {
        var gstins = keys.Select(k => k.Gstin.Trim().ToUpperInvariant()).Distinct().ToArray();
        var invoiceNumbers = keys.Select(k => k.InvoiceNumber.Trim().ToUpperInvariant()).Distinct().ToArray();
        var keySet = keys.Select(x => $"{x.Gstin.Trim().ToUpperInvariant()}|{x.InvoiceNumber.Trim().ToUpperInvariant()}")
            .ToHashSet(StringComparer.Ordinal);

        var records = await _dbContext.GstInvoices
            .Where(x => x.SourceType == sourceType)
            .Where(x => gstins.Contains(x.Gstin))
            .Where(x => invoiceNumbers.Contains(x.InvoiceNumber))
            .ToArrayAsync(cancellationToken);

        return records
            .Where(x => keySet.Contains($"{x.Gstin.Trim().ToUpperInvariant()}|{x.InvoiceNumber.Trim().ToUpperInvariant()}"))
            .ToArray();
    }

    public async Task UpdateBatchStatusAsync(Guid uploadBatchId, UploadBatchStatus status, string? errorMessage, CancellationToken cancellationToken)
    {
        var batch = await _dbContext.GstUploadBatches.FirstOrDefaultAsync(x => x.Id == uploadBatchId, cancellationToken);
        if (batch is null)
        {
            return;
        }

        batch.Status = status;
        batch.ErrorMessage = errorMessage;
        batch.UpdatedAtUtc = DateTime.UtcNow;
        batch.ProcessedAtUtc = status is UploadBatchStatus.Completed or UploadBatchStatus.Failed ? DateTime.UtcNow : batch.ProcessedAtUtc;
    }

    private static IQueryable<GstInvoice> ApplySorting(IQueryable<GstInvoice> query, string sortBy, string sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "gstin" => desc ? query.OrderByDescending(x => x.Gstin) : query.OrderBy(x => x.Gstin),
            "invoicenumber" => desc ? query.OrderByDescending(x => x.InvoiceNumber) : query.OrderBy(x => x.InvoiceNumber),
            "status" => desc ? query.OrderByDescending(x => x.ReconciliationStatus) : query.OrderBy(x => x.ReconciliationStatus),
            "amount" => desc ? query.OrderByDescending(x => x.TotalAmount) : query.OrderBy(x => x.TotalAmount),
            _ => desc ? query.OrderByDescending(x => x.InvoiceDate) : query.OrderBy(x => x.InvoiceDate)
        };
    }

    public Task AddSessionAsync(ReconciliationSession session, CancellationToken cancellationToken)
    {
        return _dbContext.ReconciliationSessions.AddAsync(session, cancellationToken).AsTask();
    }
}
