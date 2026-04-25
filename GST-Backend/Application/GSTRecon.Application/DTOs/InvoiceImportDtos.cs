namespace GSTRecon.Application.DTOs;

public sealed record GstInvoiceImportDto(
    string Gstin,
    string InvoiceNumber,
    DateOnly Date,
    decimal TaxableValue,
    decimal TaxAmount);

public sealed record InvoiceImportErrorDto(
    int RowNumber,
    string Message);

public sealed record InvoiceImportResultDto(
    bool IsValid,
    IReadOnlyCollection<GstInvoiceImportDto> Invoices,
    IReadOnlyCollection<InvoiceImportErrorDto> Errors);
