using GSTRecon.Domain.Enums;

namespace GSTRecon.Domain.Entities;

public sealed class GstUploadBatch
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public InvoiceSourceType SourceType { get; set; }
    public UploadBatchStatus Status { get; set; }
    public int TotalRows { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime UploadedAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;

    public ICollection<GstInvoice> Invoices { get; set; } = new List<GstInvoice>();
}
