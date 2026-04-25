using GSTRecon.Domain.Enums;

namespace GSTRecon.Domain.Entities;

public sealed class ReconciliationSession
{
    public Guid Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Gstin { get; set; } = string.Empty;
    public string? Pan { get; set; }
    public string FinancialYear { get; set; } = string.Empty;
    public string ReturnType { get; set; } = string.Empty;
    public ReconciliationSessionStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
