using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Enums;

namespace GSTRecon.Application.Services;

public sealed class ReconciliationEngineService : IReconciliationEngineService
{
    public Task<ReconciliationEngineResultDto> ReconcilePurchaseVsGstr2AAsync(
        IReadOnlyCollection<ReconciliationEngineInvoiceDto> purchaseInvoices,
        IReadOnlyCollection<ReconciliationEngineInvoiceDto> gstr2AInvoices,
        ReconciliationEngineOptionsDto? options,
        CancellationToken cancellationToken)
    {
        var effectiveOptions = options ?? new ReconciliationEngineOptionsDto();
        var gstList = gstr2AInvoices as IList<ReconciliationEngineInvoiceDto> ?? gstr2AInvoices.ToList();
        var gstUsed = new bool[gstList.Count];
        var results = new List<ReconciliationMatchResultDto>(purchaseInvoices.Count + gstr2AInvoices.Count);

        var exactIndex = BuildExactIndex(gstList);
        var partialIndex = BuildPartialIndex(gstList);

        var unmatchedPurchases = new List<ReconciliationEngineInvoiceDto>();
        var matchedCount = 0;
        var partialCount = 0;
        var missingInGstCount = 0;

        foreach (var purchase in purchaseInvoices)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (TryExactMatch(purchase, gstList, gstUsed, exactIndex, out var exactMatch))
            {
                matchedCount++;
                results.Add(ToResult(purchase, exactMatch, ReconciliationStatus.Matched));
                continue;
            }

            unmatchedPurchases.Add(purchase);
        }

        foreach (var purchase in unmatchedPurchases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (TryPartialMatch(purchase, gstList, gstUsed, partialIndex, effectiveOptions, out var partialMatch))
            {
                partialCount++;
                results.Add(ToResult(purchase, partialMatch, ReconciliationStatus.Partial));
                continue;
            }

            missingInGstCount++;
            results.Add(ToResult(purchase, null, ReconciliationStatus.MissingInGST));
        }

        var missingInBooksCount = 0;
        for (var i = 0; i < gstList.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (gstUsed[i])
            {
                continue;
            }

            missingInBooksCount++;
            results.Add(ToResult(null, gstList[i], ReconciliationStatus.MissingInBooks));
        }

        return Task.FromResult(new ReconciliationEngineResultDto(
            TotalPurchaseInvoices: purchaseInvoices.Count,
            TotalGstInvoices: gstr2AInvoices.Count,
            MatchedCount: matchedCount,
            PartialCount: partialCount,
            MissingInGstCount: missingInGstCount,
            MissingInBooksCount: missingInBooksCount,
            Results: results));
    }

    private static Dictionary<(string Gstin, string InvoiceNumber, DateOnly Date, decimal Amount), Queue<int>> BuildExactIndex(
        IList<ReconciliationEngineInvoiceDto> gstList)
    {
        var index = new Dictionary<(string Gstin, string InvoiceNumber, DateOnly Date, decimal Amount), Queue<int>>(gstList.Count);

        for (var i = 0; i < gstList.Count; i++)
        {
            var record = gstList[i];
            var key = (
                Normalize(record.Gstin),
                Normalize(record.InvoiceNumber),
                record.InvoiceDate,
                NormalizeAmount(record.InvoiceAmount));

            if (!index.TryGetValue(key, out var bucket))
            {
                bucket = new Queue<int>();
                index[key] = bucket;
            }

            bucket.Enqueue(i);
        }

        return index;
    }

    private static Dictionary<(string Gstin, string InvoiceNumber), List<int>> BuildPartialIndex(IList<ReconciliationEngineInvoiceDto> gstList)
    {
        var index = new Dictionary<(string Gstin, string InvoiceNumber), List<int>>(gstList.Count);
        for (var i = 0; i < gstList.Count; i++)
        {
            var record = gstList[i];
            var key = (Normalize(record.Gstin), Normalize(record.InvoiceNumber));
            if (!index.TryGetValue(key, out var bucket))
            {
                bucket = new List<int>(1);
                index[key] = bucket;
            }

            bucket.Add(i);
        }

        return index;
    }

    private static bool TryExactMatch(
        ReconciliationEngineInvoiceDto purchase,
        IList<ReconciliationEngineInvoiceDto> gstList,
        bool[] gstUsed,
        Dictionary<(string Gstin, string InvoiceNumber, DateOnly Date, decimal Amount), Queue<int>> exactIndex,
        out ReconciliationEngineInvoiceDto? exactMatch)
    {
        exactMatch = null;
        var key = (Normalize(purchase.Gstin), Normalize(purchase.InvoiceNumber), purchase.InvoiceDate, NormalizeAmount(purchase.InvoiceAmount));

        if (!exactIndex.TryGetValue(key, out var bucket))
        {
            return false;
        }

        while (bucket.Count > 0)
        {
            var candidateIndex = bucket.Dequeue();
            if (gstUsed[candidateIndex])
            {
                continue;
            }

            gstUsed[candidateIndex] = true;
            exactMatch = gstList[candidateIndex];
            return true;
        }

        return false;
    }

    private static bool TryPartialMatch(
        ReconciliationEngineInvoiceDto purchase,
        IList<ReconciliationEngineInvoiceDto> gstList,
        bool[] gstUsed,
        Dictionary<(string Gstin, string InvoiceNumber), List<int>> partialIndex,
        ReconciliationEngineOptionsDto options,
        out ReconciliationEngineInvoiceDto? partialMatch)
    {
        partialMatch = null;
        var key = (Normalize(purchase.Gstin), Normalize(purchase.InvoiceNumber));
        if (!partialIndex.TryGetValue(key, out var candidates))
        {
            return false;
        }

        var selectedIndex = -1;
        var bestDateDiff = int.MaxValue;
        var bestAmountDiff = decimal.MaxValue;
        var amountToleranceFraction = options.PartialMatchAmountTolerancePercent / 100m;

        foreach (var candidateIndex in candidates)
        {
            if (gstUsed[candidateIndex])
            {
                continue;
            }

            var candidate = gstList[candidateIndex];
            var dateDiff = Math.Abs(candidate.InvoiceDate.DayNumber - purchase.InvoiceDate.DayNumber);
            if (dateDiff > options.PartialMatchDateToleranceDays)
            {
                continue;
            }

            var amountDiff = Math.Abs(candidate.InvoiceAmount - purchase.InvoiceAmount);
            var baseAmount = purchase.InvoiceAmount == 0m ? 1m : Math.Abs(purchase.InvoiceAmount);
            var amountDiffPercent = amountDiff / baseAmount;
            if (amountDiffPercent > amountToleranceFraction)
            {
                continue;
            }

            if (dateDiff < bestDateDiff || (dateDiff == bestDateDiff && amountDiff < bestAmountDiff))
            {
                selectedIndex = candidateIndex;
                bestDateDiff = dateDiff;
                bestAmountDiff = amountDiff;
            }
        }

        if (selectedIndex < 0)
        {
            return false;
        }

        gstUsed[selectedIndex] = true;
        partialMatch = gstList[selectedIndex];
        return true;
    }

    private static ReconciliationMatchResultDto ToResult(
        ReconciliationEngineInvoiceDto? purchase,
        ReconciliationEngineInvoiceDto? gst,
        ReconciliationStatus status)
    {
        return new ReconciliationMatchResultDto(
            PurchaseRecordId: purchase?.RecordId,
            GstRecordId: gst?.RecordId,
            Gstin: purchase?.Gstin ?? gst?.Gstin ?? string.Empty,
            InvoiceNumber: purchase?.InvoiceNumber ?? gst?.InvoiceNumber ?? string.Empty,
            PurchaseInvoiceDate: purchase?.InvoiceDate,
            GstInvoiceDate: gst?.InvoiceDate,
            PurchaseInvoiceAmount: purchase?.InvoiceAmount,
            GstInvoiceAmount: gst?.InvoiceAmount,
            Status: status);
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();
    private static decimal NormalizeAmount(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
