$ErrorActionPreference = "Stop"

$Solution = Join-Path $PSScriptRoot "AIEW.AIEngineering.slnx"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " AIEW AI ENGINEERING - BUILD & TEST" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "`n[1/2] Building solution..." -ForegroundColor Yellow

dotnet build $Solution

if ($LASTEXITCODE -ne 0) {
    Write-Host "BUILD FAILED" -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "`n[2/2] Running unit tests..." -ForegroundColor Yellow

dotnet test $Solution --no-build

if ($LASTEXITCODE -ne 0) {
    Write-Host "TESTS FAILED" -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "`n========================================" -ForegroundColor Green
Write-Host " BUILD AND TEST COMPLETED SUCCESSFULLY" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
