using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Infrastructure.Jobs;

public sealed class ReconciliationProcessingJob : IReconciliationProcessingJob
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReconciliationEngineService _reconciliationEngineService;

    public ReconciliationProcessingJob(IUnitOfWork unitOfWork, IReconciliationEngineService reconciliationEngineService)
    {
        _unitOfWork = unitOfWork;
        _reconciliationEngineService = reconciliationEngineService;
    }

    public async Task ProcessUploadBatchAsync(Guid uploadBatchId, CancellationToken cancellationToken)
    {
        await _unitOfWork.ReconciliationRepository.UpdateBatchStatusAsync(
            uploadBatchId,
            UploadBatchStatus.Processing,
            null,
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            var batchInvoices = await _unitOfWork.ReconciliationRepository.GetBatchInvoicesAsync(uploadBatchId, cancellationToken);
            if (batchInvoices.Count == 0)
            {
                await _unitOfWork.ReconciliationRepository.UpdateBatchStatusAsync(
                    uploadBatchId,
                    UploadBatchStatus.Failed,
                    "No invoices found for uploaded batch.",
                    cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return;
            }

            var sourceType = batchInvoices.First().SourceType;
            var counterpartyType = sourceType == InvoiceSourceType.Purchase ? InvoiceSourceType.Gstr2A : InvoiceSourceType.Purchase;
            var keys = batchInvoices.Select(x => (x.Gstin, x.InvoiceNumber)).Distinct().ToArray();
            var counterparty = await _unitOfWork.ReconciliationRepository.GetCounterpartyInvoicesAsync(counterpartyType, keys, cancellationToken);

            var purchase = sourceType == InvoiceSourceType.Purchase ? batchInvoices : counterparty;
            var gstr2A = sourceType == InvoiceSourceType.Gstr2A ? batchInvoices : counterparty;

            var engineResult = await _reconciliationEngineService.ReconcilePurchaseVsGstr2AAsync(
                purchase.Select(MapToEngineDto).ToArray(),
                gstr2A.Select(MapToEngineDto).ToArray(),
                new ReconciliationEngineOptionsDto(),
                cancellationToken);

            var statusById = new Dictionary<Guid, ReconciliationStatus>();
            foreach (var row in engineResult.Results)
            {
                if (row.PurchaseRecordId is not null && Guid.TryParse(row.PurchaseRecordId, out var purchaseId))
                {
                    statusById[purchaseId] = row.Status;
                }

                if (row.GstRecordId is not null && Guid.TryParse(row.GstRecordId, out var gstId))
                {
                    statusById[gstId] = row.Status;
                }
            }

            var utcNow = DateTime.UtcNow;
            foreach (var invoice in batchInvoices.Concat(counterparty))
            {
                if (!statusById.TryGetValue(invoice.Id, out var status))
                {
                    continue;
                }

                invoice.ReconciliationStatus = status;
                invoice.UpdatedAtUtc = utcNow;
                invoice.UpdatedBy = "hangfire-job";
            }

            await _unitOfWork.ReconciliationRepository.UpdateBatchStatusAsync(
                uploadBatchId,
                UploadBatchStatus.Completed,
                null,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _unitOfWork.ReconciliationRepository.UpdateBatchStatusAsync(
                uploadBatchId,
                UploadBatchStatus.Failed,
                ex.Message,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw;
        }
    }

    private static ReconciliationEngineInvoiceDto MapToEngineDto(Domain.Entities.GstInvoice invoice)
    {
        return new ReconciliationEngineInvoiceDto(
            invoice.Id.ToString(),
            invoice.Gstin,
            invoice.InvoiceNumber,
            invoice.InvoiceDate,
            invoice.TotalAmount);
    }
}
