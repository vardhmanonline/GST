# GST Reconciliation Reference

## Recommended Backend Layout

```txt
src/
  GSTRecon.API/
  GSTRecon.Application/
  GSTRecon.Domain/
  GSTRecon.Infrastructure/
tests/
  GSTRecon.Application.Tests/
  GSTRecon.API.IntegrationTests/
```

## Suggested Core Domain Entities

- `GstInvoice`
- `ReconciliationRun`
- `ReconciliationResult`
- `VendorRiskProfile`
- `AuditTrailEntry`
- `UploadedFileBatch`

## Suggested Enums

- `ReconciliationStatus`: `Matched`, `Mismatched`, `MissingInPortal`, `MissingInBooks`
- `UserRole`: `Admin`, `Accountant`, `Auditor`
- `ReturnType`: `GSTR2A`, `GSTR2B`, `GSTR1`, `PurchaseRegister`, `SalesRegister`

## Service Design Guidance

- Keep matching logic in Application services, not controllers.
- Keep persistence logic in repositories.
- Prefer pure functions for match scoring where possible.
- Separate parse, validate, reconcile, and report steps.

## Matching Strategy Baseline

1. Normalize keys:
   - GSTIN
   - InvoiceNumber
   - InvoiceDate (timezone-safe)
   - TaxableValue / TaxAmount / TotalAmount
2. Exact match pass.
3. Tolerance/near match pass (configurable).
4. Classify unmatched items into portal-missing/books-missing.
5. Persist outcomes with reason codes for auditability.

## Validation Rules Baseline

- Reject files missing required columns.
- Reject malformed GSTIN, invalid date, negative tax values (unless credit note flow supports it).
- Track row-level validation errors for downloadable error reports.

## Angular Guidance

- Keep feature routing isolated per module.
- Create shared table/filter/pagination components for report-heavy screens.
- Use interceptors for JWT and global API error handling.
- Use route guards for role-based authorization in UI.

## Test Coverage Baseline

- Unit tests:
  - Reconciliation service (match/no match/near match)
  - Validators
  - Risk scoring
- Integration tests:
  - Upload endpoint
  - Reconciliation trigger endpoint
  - Summary/report endpoints
  - Auth-protected endpoints by role
