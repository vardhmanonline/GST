using System.Globalization;
using CsvHelper;
using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using ClosedXML.Excel;

namespace GSTRecon.Infrastructure.Services;

public sealed class InvoiceFileParserService : IInvoiceFileParserService
{
    private static readonly string[] SupportedExtensions = [".csv", ".xlsx"];
    private static readonly string[] RequiredHeaders =
    [
        "GSTIN",
        "Invoice Number",
        "Date",
        "Taxable Value",
        "Tax Amount"
    ];

    public async Task<InvoiceImportResultDto> ParseAsync(Stream fileStream, string fileName, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!SupportedExtensions.Contains(extension))
        {
            return new InvoiceImportResultDto(
                IsValid: false,
                Invoices: [],
                Errors: [new InvoiceImportErrorDto(0, "Invalid file format. Only .csv and .xlsx are supported.")]);
        }

        return extension switch
        {
            ".csv" => await ParseCsvAsync(fileStream, cancellationToken),
            ".xlsx" => ParseExcel(fileStream),
            _ => new InvoiceImportResultDto(false, [], [new InvoiceImportErrorDto(0, "Unsupported file format.")])
        };
    }

    private static async Task<InvoiceImportResultDto> ParseCsvAsync(Stream stream, CancellationToken cancellationToken)
    {
        var invoices = new List<GstInvoiceImportDto>();
        var errors = new List<InvoiceImportErrorDto>();

        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        if (!await csv.ReadAsync() || !csv.ReadHeader())
        {
            return new InvoiceImportResultDto(false, [], [new InvoiceImportErrorDto(0, "File is empty or missing header row.")]);
        }

        var headers = csv.HeaderRecord ?? [];
        ValidateHeaders(headers, errors);
        if (errors.Count > 0)
        {
            return new InvoiceImportResultDto(false, [], errors);
        }

        var row = 1;
        while (await csv.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            row++;
            TryParseRow(
                row,
                csv.GetField("GSTIN"),
                csv.GetField("Invoice Number"),
                csv.GetField("Date"),
                csv.GetField("Taxable Value"),
                csv.GetField("Tax Amount"),
                invoices,
                errors);
        }

        return new InvoiceImportResultDto(errors.Count == 0, invoices, errors);
    }

    private static InvoiceImportResultDto ParseExcel(Stream stream)
    {
        var invoices = new List<GstInvoiceImportDto>();
        var errors = new List<InvoiceImportErrorDto>();

        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet is null)
        {
            return new InvoiceImportResultDto(false, [], [new InvoiceImportErrorDto(0, "Excel file has no worksheet.")]);
        }

        var headerCells = worksheet.Row(1).CellsUsed().Select(cell => cell.GetString()).ToArray();
        ValidateHeaders(headerCells, errors);
        if (errors.Count > 0)
        {
            return new InvoiceImportResultDto(false, [], errors);
        }

        var usedRows = worksheet.RowsUsed().ToArray();
        for (var index = 1; index < usedRows.Length; index++)
        {
            var row = usedRows[index];
            TryParseRow(
                row.RowNumber(),
                row.Cell(1).GetString(),
                row.Cell(2).GetString(),
                row.Cell(3).GetString(),
                row.Cell(4).GetString(),
                row.Cell(5).GetString(),
                invoices,
                errors);
        }

        return new InvoiceImportResultDto(errors.Count == 0, invoices, errors);
    }

    private static void ValidateHeaders(IReadOnlyList<string> headers, ICollection<InvoiceImportErrorDto> errors)
    {
        foreach (var required in RequiredHeaders)
        {
            var found = headers.Any(header => NormalizeHeader(header) == NormalizeHeader(required));
            if (!found)
            {
                errors.Add(new InvoiceImportErrorDto(1, $"Missing required column: {required}"));
            }
        }
    }

    private static void TryParseRow(
        int rowNumber,
        string? gstinRaw,
        string? invoiceNumberRaw,
        string? dateRaw,
        string? taxableValueRaw,
        string? taxAmountRaw,
        ICollection<GstInvoiceImportDto> invoices,
        ICollection<InvoiceImportErrorDto> errors)
    {
        var gstin = (gstinRaw ?? string.Empty).Trim();
        var invoiceNumber = (invoiceNumberRaw ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(gstin) || gstin.Length != 15)
        {
            errors.Add(new InvoiceImportErrorDto(rowNumber, "GSTIN must be 15 characters."));
            return;
        }

        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            errors.Add(new InvoiceImportErrorDto(rowNumber, "Invoice Number is required."));
            return;
        }

        if (!TryParseDate(dateRaw, out var invoiceDate))
        {
            errors.Add(new InvoiceImportErrorDto(rowNumber, "Invalid Date format."));
            return;
        }

        if (!decimal.TryParse(taxableValueRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var taxableValue))
        {
            errors.Add(new InvoiceImportErrorDto(rowNumber, "Invalid Taxable Value."));
            return;
        }

        if (!decimal.TryParse(taxAmountRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var taxAmount))
        {
            errors.Add(new InvoiceImportErrorDto(rowNumber, "Invalid Tax Amount."));
            return;
        }

        invoices.Add(new GstInvoiceImportDto(
            Gstin: gstin,
            InvoiceNumber: invoiceNumber,
            Date: invoiceDate,
            TaxableValue: taxableValue,
            TaxAmount: taxAmount));
    }

    private static bool TryParseDate(string? raw, out DateOnly date)
    {
        date = default;
        var value = (raw ?? string.Empty).Trim();
        if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            return true;
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateTime))
        {
            date = DateOnly.FromDateTime(dateTime);
            return true;
        }

        return false;
    }

    private static string NormalizeHeader(string header) => header.Trim().Replace("_", " ").ToUpperInvariant();
}
