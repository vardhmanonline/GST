param(
    [string]$RootPath = "."
)

$requiredPaths = @(
    "API",
    "Application",
    "Domain",
    "Infrastructure",
    "modules/auth",
    "modules/dashboard",
    "modules/reconciliation",
    "modules/reports",
    "modules/shared",
    "modules/core"
)

$missing = @()

foreach ($path in $requiredPaths) {
    $fullPath = Join-Path $RootPath $path
    if (-not (Test-Path $fullPath)) {
        $missing += $path
    }
}

if ($missing.Count -eq 0) {
    Write-Host "OK: Required architecture folders found."
    exit 0
}

Write-Host "Missing required folders:"
foreach ($item in $missing) {
    Write-Host "- $item"
}
exit 1
