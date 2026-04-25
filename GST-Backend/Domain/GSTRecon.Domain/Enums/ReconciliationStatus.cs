namespace GSTRecon.Domain.Enums;

public enum ReconciliationStatus
{
    Unprocessed = 0,
    Matched = 1,
    Partial = 2,
    MissingInGST = 3,
    MissingInBooks = 4,
    // Legacy values retained for backward compatibility with existing APIs.
    Mismatched = 2,
    MissingInPortal = 3
}
