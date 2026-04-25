using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Application.Services;
using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Tests;

public sealed class ReconciliationServiceTests
{
    [Fact]
    public async Task GetSummaryAsync_ReturnsExpectedCounts()
    {
        var invoices = new List<GstInvoice>
        {
            new() { Id = Guid.NewGuid(), Gstin = "27ABCDE1234F1Z5", InvoiceNumber = "INV-1", InvoiceDate = new DateOnly(2026, 4, 1), TaxAmount = 100, ReconciliationStatus = ReconciliationStatus.Matched, IsItcEligible = true },
            new() { Id = Guid.NewGuid(), Gstin = "27ABCDE1234F1Z5", InvoiceNumber = "INV-2", InvoiceDate = new DateOnly(2026, 4, 2), TaxAmount = 90, ReconciliationStatus = ReconciliationStatus.Mismatched, IsItcEligible = false },
            new() { Id = Guid.NewGuid(), Gstin = "27ABCDE1234F1Z5", InvoiceNumber = "INV-3", InvoiceDate = new DateOnly(2026, 4, 3), TaxAmount = 80, ReconciliationStatus = ReconciliationStatus.MissingInPortal, IsItcEligible = true }
        };

        var service = new ReconciliationService(new FakeUnitOfWork(invoices), new FakeBackgroundJobScheduler());
        var summary = await service.GetSummaryAsync(1, 10, CancellationToken.None);

        Assert.Equal(3, summary.TotalInvoices);
        Assert.Equal(1, summary.MatchedCount);
        Assert.Equal(1, summary.MismatchedCount);
        Assert.Equal(1, summary.MissingInPortalCount);
        Assert.Equal(0, summary.MissingInBooksCount);
        Assert.Equal(180, summary.ItcEligibleAmount);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public FakeUnitOfWork(IReadOnlyCollection<GstInvoice> invoices)
        {
            ReconciliationRepository = new FakeRepository(invoices);
        }

        public IReconciliationRepository ReconciliationRepository { get; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(0);
    }

    private sealed class FakeRepository : IReconciliationRepository
    {
        private readonly IReadOnlyCollection<GstInvoice> _invoices;

        public FakeRepository(IReadOnlyCollection<GstInvoice> invoices)
        {
            _invoices = invoices;
        }

        public Task<int> CountAsync(CancellationToken cancellationToken) => Task.FromResult(_invoices.Count);

        public Task<IReadOnlyCollection<GstInvoice>> GetInvoicesAsync(int skip, int take, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<GstInvoice>>(_invoices.Skip(skip).Take(take).ToArray());
        }

        public Task<PagedResultDto<GstInvoice>> GetResultsAsync(ReconciliationResultQueryDto query, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<DashboardSummaryMetricsDto> GetDashboardSummaryAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<Guid> CreateUploadBatchAsync(string fileName, InvoiceSourceType sourceType, string uploadedBy, int totalRows, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task AddInvoicesAsync(IReadOnlyCollection<GstInvoice> invoices, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<IReadOnlyCollection<GstInvoice>> GetBatchInvoicesAsync(Guid uploadBatchId, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<IReadOnlyCollection<GstInvoice>> GetCounterpartyInvoicesAsync(InvoiceSourceType sourceType, IReadOnlyCollection<(string Gstin, string InvoiceNumber)> keys, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task UpdateBatchStatusAsync(Guid uploadBatchId, UploadBatchStatus status, string? errorMessage, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task AddSessionAsync(ReconciliationSession session, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    private sealed class FakeBackgroundJobScheduler : IBackgroundJobScheduler
    {
        public void EnqueueReconciliationProcessing(Guid uploadBatchId)
        {
        }
    }
}
