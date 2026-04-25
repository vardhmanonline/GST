using GSTRecon.Domain.Enums;

namespace GSTRecon.Domain.Entities;

public sealed class GstInvoice
{
    public Guid Id { get; set; }
    public Guid UploadBatchId { get; set; }
    public string Gstin { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateOnly InvoiceDate { get; set; }
    public decimal TaxableValue { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public InvoiceSourceType SourceType { get; set; }
    public bool IsPortalRecord { get; set; }
    public bool IsItcEligible { get; set; }
    public ReconciliationStatus ReconciliationStatus { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;

    public GstUploadBatch? UploadBatch { get; set; }
}
