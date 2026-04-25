using System.Text;
using GSTRecon.Infrastructure.Services;

namespace GSTRecon.Application.Tests;

public sealed class InvoiceFileParserServiceTests
{
    [Fact]
    public async Task ParseAsync_ValidCsv_ReturnsInvoices()
    {
        const string csv = """
GSTIN,Invoice Number,Date,Taxable Value,Tax Amount
27ABCDE1234F1Z5,INV-100,2026-04-10,1000.50,180.09
""";

        var parser = new InvoiceFileParserService();
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var result = await parser.ParseAsync(stream, "invoices.csv", CancellationToken.None);

        Assert.True(result.IsValid);
        Assert.Single(result.Invoices);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_InvalidHeaders_ReturnsErrors()
    {
        const string csv = """
GSTIN,Invoice Number,Date,Taxable Value
27ABCDE1234F1Z5,INV-100,2026-04-10,1000.50
""";

        var parser = new InvoiceFileParserService();
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var result = await parser.ParseAsync(stream, "invoices.csv", CancellationToken.None);

        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
        Assert.Contains(result.Errors, e => e.Message.Contains("Tax Amount", StringComparison.Ordinal));
    }
}
