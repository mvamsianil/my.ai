
$ErrorActionPreference = "Stop"

$solutionPath = Join-Path $PSScriptRoot "AIEW.BuildingBlocks.slnx"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " AIEW - BUILD AND TEST VERIFICATION" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Validate solution file
if (-not (Test-Path $solutionPath)) {
    Write-Host "Solution file not found: $solutionPath" -ForegroundColor Red
    exit 1
}

# Step 1: Build
Write-Host ""
Write-Host "[1/2] Building solution..." -ForegroundColor Yellow

dotnet build $solutionPath

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "BUILD FAILED. Tests will not run." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "BUILD SUCCEEDED." -ForegroundColor Green

# Step 2: Run tests
Write-Host ""
Write-Host "[2/2] Running automated tests..." -ForegroundColor Yellow

dotnet test $solutionPath --no-build --no-restore

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "TESTS FAILED." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host " BUILD AND TEST COMPLETED SUCCESSFULLY" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
