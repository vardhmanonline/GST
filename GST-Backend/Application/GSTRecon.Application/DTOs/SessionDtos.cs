namespace GSTRecon.Application.DTOs;

public sealed record CreateSessionRequest(
    string ClientName,
    string Gstin,
    string? Pan,
    string FinancialYear,
    string ReturnType);

public sealed record SessionResponse(
    Guid Id,
    string Status,
    DateTime CreatedDate);
