using GSTRecon.Application.Interfaces;
using GSTRecon.Application.Services;
using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Tests.Application;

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

        var service = new ReconciliationService(new FakeUnitOfWork(invoices));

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
            var result = _invoices.Skip(skip).Take(take).ToArray();
            return Task.FromResult<IReadOnlyCollection<GstInvoice>>(result);
        }
    }
}
