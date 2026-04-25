---
name: gst-reconciliation-app
description: Designs and scaffolds a production-ready GST reconciliation system using Angular and .NET 8 with Clean Architecture, JWT auth, Hangfire jobs, and reporting workflows. Use when building GST reconciliation modules, generating backend/frontend code, or enforcing architecture rules for GSTR-2A/2B, GSTR-1, ITC, and mismatch analysis.
---

# GST Reconciliation Application

## Purpose

Use this skill to generate consistent, enterprise-grade implementation plans and code for a GST reconciliation product that compares portal data with books, tracks ITC, and produces audit-ready outputs.

## Non-Negotiable Architecture

- Use Clean Architecture:
  - `API`: controllers only, no business logic
  - `Application`: services, DTOs, interfaces, use cases
  - `Domain`: entities, enums, core rules
  - `Infrastructure`: EF Core, repositories, external integrations
- Enforce Dependency Injection for all services.
- Use Repository + Unit of Work.
- Use DTOs for all API contracts.
- Never access database objects directly from controllers.

## Required Backend Pattern

When generating a new feature, always produce:
- Entity
- DTO(s)
- Interface(s)
- Service implementation
- Controller endpoint(s)
- Validation (FluentValidation)
- Tests (unit + integration where applicable)

Use:
- .NET 8 Web API
- EF Core + SQL Server
- Hangfire for background work
- Serilog for structured logs
- Async/await end-to-end
- Centralized exception handling

## Required Frontend Pattern

Use Angular with reusable modules/components:
- Feature folders under:
  - `modules/auth`
  - `modules/dashboard`
  - `modules/reconciliation`
  - `modules/reports`
  - `modules/shared`
  - `modules/core`
- Reactive forms for all data-entry flows.
- Service layer for API calls.
- Angular Material or PrimeNG UI components.
- RxJS for reactive flows; NgRx when shared/complex state justifies it.

## Authentication and Access Rules

- JWT authentication with refresh token flow.
- Role-based authorization:
  - `Admin`
  - `Accountant`
  - `Auditor`
- Secure all sensitive endpoints by policy/role.

## GST Feature Requirements

Ensure generated solutions can support:
- File upload (Excel/CSV/JSON)
- Parsing for GSTR-2A/2B, purchase register, GSTR-1, sales register
- Reconciliation matching by GSTIN, invoice number, date, amount
- Status outputs:
  - `Matched`
  - `Mismatched`
  - `MissingInPortal`
  - `MissingInBooks`
- Vendor-wise mismatch analytics and risk scoring
- Manual override + comments + audit trail
- Exportable reports (Excel/PDF)
- Dashboard cards and trends

## API Conventions

- Use REST naming, e.g.:
  - `GET /api/reconciliation`
  - `POST /api/reconciliation/upload`
- Return standardized envelope:

```json
{
  "success": true,
  "data": {},
  "message": ""
}
```

## Performance and Reliability Rules

- Always paginate list endpoints.
- Run heavy reconciliation in background jobs (Hangfire).
- Use caching where appropriate for summaries/lookups.
- Validate file structure before processing.
- Avoid hardcoded constants; use configuration/options.

## Anti-Patterns to Reject

- Business logic in controllers
- Direct database access in UI code
- Missing validation on request models
- Synchronous long-running processing in request thread

## Workflow

Use this checklist while implementing:

```md
Task Progress:
- [ ] Model domain entities and enums
- [ ] Define DTOs and validators
- [ ] Add interfaces in Application
- [ ] Implement repositories + unit of work in Infrastructure
- [ ] Implement services with async methods
- [ ] Expose controllers with clean endpoints
- [ ] Add authz policies and JWT checks
- [ ] Add Hangfire jobs for heavy processing
- [ ] Add Angular UI + services + reactive forms
- [ ] Add tests (unit and integration)
```

## Prompt Templates

Use these prompts directly:
- "Create a reconciliation service using Clean Architecture"
- "Generate Angular upload component with progress bar"
- "Create EF Core entity for GST invoice"
- "Build dashboard with charts for GST summary"

## Additional Resources

- Detailed implementation guidance: [reference.md](reference.md)
- Utility scripts:
  - [scripts/print-checklist.ps1](scripts/print-checklist.ps1)
  - [scripts/validate-structure.ps1](scripts/validate-structure.ps1)
