using GSTRecon.Application.DTOs;
using GSTRecon.Application.Services;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Tests;

public sealed class ReconciliationEngineServiceTests
{
    [Fact]
    public async Task ReconcilePurchaseVsGstr2AAsync_AppliesExactPartialAndMissingRules()
    {
        var purchaseInvoices = new[]
        {
            new ReconciliationEngineInvoiceDto("P-1", "27ABCDE1234F1Z5", "INV-100", new DateOnly(2026, 4, 10), 1000m),
            new ReconciliationEngineInvoiceDto("P-2", "27ABCDE1234F1Z5", "INV-200", new DateOnly(2026, 4, 10), 1000m),
            new ReconciliationEngineInvoiceDto("P-3", "29AAAAA1111A1Z1", "INV-300", new DateOnly(2026, 4, 10), 500m)
        };

        var gstr2AInvoices = new[]
        {
            new ReconciliationEngineInvoiceDto("G-1", "27ABCDE1234F1Z5", "INV-100", new DateOnly(2026, 4, 10), 1000m),
            new ReconciliationEngineInvoiceDto("G-2", "27ABCDE1234F1Z5", "INV-200", new DateOnly(2026, 4, 13), 1015m),
            new ReconciliationEngineInvoiceDto("G-3", "24BBBBB2222B2Z2", "INV-999", new DateOnly(2026, 4, 10), 400m)
        };

        var engine = new ReconciliationEngineService();

        var result = await engine.ReconcilePurchaseVsGstr2AAsync(
            purchaseInvoices,
            gstr2AInvoices,
            new ReconciliationEngineOptionsDto(PartialMatchDateToleranceDays: 5, PartialMatchAmountTolerancePercent: 2m),
            CancellationToken.None);

        Assert.Equal(1, result.MatchedCount);
        Assert.Equal(1, result.PartialCount);
        Assert.Equal(1, result.MissingInGstCount);
        Assert.Equal(1, result.MissingInBooksCount);

        Assert.Contains(result.Results, x => x.Status == ReconciliationStatus.Matched && x.PurchaseRecordId == "P-1" && x.GstRecordId == "G-1");
        Assert.Contains(result.Results, x => x.Status == ReconciliationStatus.Partial && x.PurchaseRecordId == "P-2" && x.GstRecordId == "G-2");
        Assert.Contains(result.Results, x => x.Status == ReconciliationStatus.MissingInGST && x.PurchaseRecordId == "P-3");
        Assert.Contains(result.Results, x => x.Status == ReconciliationStatus.MissingInBooks && x.GstRecordId == "G-3");
    }
}
