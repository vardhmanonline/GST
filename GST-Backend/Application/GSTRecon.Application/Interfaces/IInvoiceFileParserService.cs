using GSTRecon.Application.DTOs;

namespace GSTRecon.Application.Interfaces;

public interface IInvoiceFileParserService
{
    Task<InvoiceImportResultDto> ParseAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken);
}
