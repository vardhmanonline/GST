param(
    [string]$FeatureName = "GST Reconciliation Feature"
)

Write-Host "Implementation Checklist: $FeatureName"
Write-Host "---------------------------------------"
Write-Host "[ ] Domain entities and enums"
Write-Host "[ ] DTOs and validators"
Write-Host "[ ] Application interfaces"
Write-Host "[ ] Infrastructure repositories + unit of work"
Write-Host "[ ] Service implementation (async)"
Write-Host "[ ] API controller endpoints (thin controllers)"
Write-Host "[ ] JWT auth + role policies"
Write-Host "[ ] Hangfire background job flow"
Write-Host "[ ] Angular UI module, service, reactive form"
Write-Host "[ ] Unit + integration tests"
