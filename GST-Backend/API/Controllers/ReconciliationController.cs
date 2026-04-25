using GSTRecon.API.Models;
using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GSTRecon.API.Controllers;

[ApiController]
[Route("api/reconciliation")]
[Authorize(Roles = "Admin,Accountant,Auditor")]
public sealed class ReconciliationController : ControllerBase
{
    private readonly IReconciliationService _reconciliationService;

    public ReconciliationController(IReconciliationService reconciliationService)
    {
        _reconciliationService = reconciliationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<ReconciliationInvoiceDto>>>> GetInvoicesAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _reconciliationService.GetInvoicesAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<ReconciliationInvoiceDto>>.Ok(invoices));
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<ReconciliationSummaryDto>>> GetSummaryAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var summary = await _reconciliationService.GetSummaryAsync(pageNumber, pageSize, cancellationToken);
        return Ok(ApiResponse<ReconciliationSummaryDto>.Ok(summary));
    }

    [HttpPost("upload")]
    [Authorize(Roles = "Admin,Accountant")]
    public async Task<ActionResult<ApiResponse<object>>> UploadAsync(
        [FromBody] UploadReconciliationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var trackingId = await _reconciliationService.QueueUploadAsync(request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { trackingId }, "Upload queued for background processing"));
    }
}
