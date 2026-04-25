using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.DTOs;

public sealed record ReconciliationResultQueryDto(
    ReconciliationStatus? Status,
    string? Vendor,
    DateOnly? FromDate,
    DateOnly? ToDate,
    int PageNumber = 1,
    int PageSize = 50,
    string SortBy = "InvoiceDate",
    string SortDirection = "desc");

public sealed record DashboardSummaryMetricsDto(
    int TotalInvoices,
    int MatchedCount,
    int PartialCount,
    int MissingInGstCount,
    int MissingInBooksCount,
    decimal TotalTaxAmount,
    decimal TotalTaxableValue,
    decimal ItcEligibleAmount);
