using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.DTOs;

public sealed record QueueUploadInvoicesRequestDto(
    string FileName,
    InvoiceSourceType SourceType,
    string UploadedBy,
    IReadOnlyCollection<GstInvoiceImportDto> Invoices);

public sealed record QueueUploadInvoicesResponseDto(
    Guid UploadBatchId,
    string Message);
