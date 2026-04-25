using GSTRecon.Domain.Enums;

namespace GSTRecon.Domain.Entities;

public sealed class GstInvoice
{
    public Guid Id { get; set; }
    public string Gstin { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateOnly InvoiceDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public bool IsPortalRecord { get; set; }
    public bool IsItcEligible { get; set; }
    public ReconciliationStatus ReconciliationStatus { get; set; }
}
