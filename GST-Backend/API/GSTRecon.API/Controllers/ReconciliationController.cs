using GSTRecon.API.Models;
using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GSTRecon.API.Controllers;

[ApiController]
[Route("api/reconciliation")]
[Authorize(Roles = "Admin,Accountant,Auditor")]
public sealed class ReconciliationController : ControllerBase
{
    private readonly IReconciliationService _reconciliationService;
    private readonly IInvoiceFileParserService _invoiceFileParserService;

    public ReconciliationController(
        IReconciliationService reconciliationService,
        IInvoiceFileParserService invoiceFileParserService)
    {
        _reconciliationService = reconciliationService;
        _invoiceFileParserService = invoiceFileParserService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResultDto<ReconciliationInvoiceDto>>>> GetInvoicesAsync(
        [FromQuery] ReconciliationStatus? status,
        [FromQuery] string? vendor,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] string sortBy = "InvoiceDate",
        [FromQuery] string sortDirection = "desc",
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new ReconciliationResultQueryDto(
            Status: status,
            Vendor: vendor,
            FromDate: fromDate,
            ToDate: toDate,
            PageNumber: pageNumber,
            PageSize: pageSize,
            SortBy: sortBy,
            SortDirection: sortDirection);
        var invoices = await _reconciliationService.GetResultsAsync(query, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<ReconciliationInvoiceDto>>.Ok(invoices));
    }

    [HttpGet("dashboard/summary")]
    public async Task<ActionResult<ApiResponse<DashboardSummaryMetricsDto>>> GetSummaryAsync(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken = default)
    {
        var summary = await _reconciliationService.GetDashboardSummaryAsync(fromDate, toDate, cancellationToken);
        return Ok(ApiResponse<DashboardSummaryMetricsDto>.Ok(summary));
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

    [HttpPost("upload/invoices")]
    [Authorize(Roles = "Admin,Accountant")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<object>>> UploadInvoicesAsync(
        [FromForm] IFormFile file,
        [FromForm] InvoiceSourceType sourceType,
        [FromForm] string? uploadedBy,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Data = null,
                Message = "File is required."
            });
        }

        await using var stream = file.OpenReadStream();
        var result = await _invoiceFileParserService.ParseAsync(stream, file.FileName, cancellationToken);
        if (!result.IsValid)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Data = result,
                Message = "File validation failed."
            });
        }

        var queueResponse = await _reconciliationService.QueueUploadInvoicesAsync(
            new QueueUploadInvoicesRequestDto(
                file.FileName,
                sourceType,
                string.IsNullOrWhiteSpace(uploadedBy) ? "api-user" : uploadedBy.Trim(),
                result.Invoices),
            cancellationToken);

        return Ok(ApiResponse<object>.Ok(queueResponse, "File accepted and processing queued."));
    }

    [HttpPost("create-session")]
    public async Task<ActionResult<ApiResponse<object>>> CreateSessionAsync(
        [FromBody] CreateSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _reconciliationService.CreateSessionAsync(request, cancellationToken);
            return Ok(ApiResponse<object>.Ok(new { sessionId = response.Id }, "Session created."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Data = null,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Data = null,
                Message = "An error occurred while creating the session."
            });
        }
    }
}
