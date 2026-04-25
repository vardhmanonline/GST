using GSTRecon.Application.DTOs;

namespace GSTRecon.Application.Interfaces;

public interface IReconciliationEngineService
{
    Task<ReconciliationEngineResultDto> ReconcilePurchaseVsGstr2AAsync(
        IReadOnlyCollection<ReconciliationEngineInvoiceDto> purchaseInvoices,
        IReadOnlyCollection<ReconciliationEngineInvoiceDto> gstr2AInvoices,
        ReconciliationEngineOptionsDto? options,
        CancellationToken cancellationToken);
}
