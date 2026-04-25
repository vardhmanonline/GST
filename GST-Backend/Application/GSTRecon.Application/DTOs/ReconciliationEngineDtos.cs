using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.DTOs;

public sealed record ReconciliationEngineInvoiceDto(
    string RecordId,
    string Gstin,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    decimal InvoiceAmount);

public sealed record ReconciliationEngineOptionsDto(
    int PartialMatchDateToleranceDays = 5,
    decimal PartialMatchAmountTolerancePercent = 2m);

public sealed record ReconciliationMatchResultDto(
    string? PurchaseRecordId,
    string? GstRecordId,
    string Gstin,
    string InvoiceNumber,
    DateOnly? PurchaseInvoiceDate,
    DateOnly? GstInvoiceDate,
    decimal? PurchaseInvoiceAmount,
    decimal? GstInvoiceAmount,
    ReconciliationStatus Status);

public sealed record ReconciliationEngineResultDto(
    int TotalPurchaseInvoices,
    int TotalGstInvoices,
    int MatchedCount,
    int PartialCount,
    int MissingInGstCount,
    int MissingInBooksCount,
    IReadOnlyCollection<ReconciliationMatchResultDto> Results);
