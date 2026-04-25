using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.DTOs;

public sealed record UploadReconciliationRequestDto(
    string FileName,
    string FileType,
    string ReturnType,
    long FileSizeInBytes);

public sealed record ReconciliationInvoiceDto(
    Guid InvoiceId,
    string Gstin,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    decimal TotalAmount,
    decimal TaxAmount,
    ReconciliationStatus Status,
    bool IsItcEligible);

public sealed record ReconciliationSummaryDto(
    int TotalInvoices,
    int MatchedCount,
    int MismatchedCount,
    int MissingInPortalCount,
    int MissingInBooksCount,
    decimal ItcEligibleAmount);
