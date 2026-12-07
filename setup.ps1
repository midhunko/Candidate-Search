#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Prepares local config files and restores backend/frontend dependencies after cloning.
#>
$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repoRoot

Write-Host "==> 1. Checking local configuration files..." -ForegroundColor Cyan

$appSettingsExample = Join-Path $repoRoot "backend\src\Presentation\CandidateSearch.API\appsettings.Development.json.example"
$appSettingsTarget  = Join-Path $repoRoot "backend\src\Presentation\CandidateSearch.API\appsettings.Development.json"

if (-not (Test-Path $appSettingsTarget)) {
    # Generate a random 64-character hex signing key for local development.
    $bytes = New-Object byte[] 32
    [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
    $randomKey = ([System.BitConverter]::ToString($bytes) -replace "-", "").ToLowerInvariant()

    $content = Get-Content $appSettingsExample -Raw
    $content = $content.Replace("REPLACE_WITH_AT_LEAST_32_CHAR_SECRET_KEY", $randomKey)
    [System.IO.File]::WriteAllText($appSettingsTarget, $content)
    Write-Host "    Created appsettings.Development.json with a generated local JWT signing key." -ForegroundColor Green
} else {
    Write-Host "    appsettings.Development.json already exists (skipping)." -ForegroundColor DarkGray
}

$envExample = Join-Path $repoRoot "frontend\.env.example"
$envTarget  = Join-Path $repoRoot "frontend\.env"

if (-not (Test-Path $envTarget)) {
    Copy-Item $envExample $envTarget
    Write-Host "    Created frontend\.env from .env.example." -ForegroundColor Green
} else {
    Write-Host "    frontend\.env already exists (skipping)." -ForegroundColor DarkGray
}

Write-Host "==> 2. Restoring .NET tools and NuGet packages..." -ForegroundColor Cyan
Push-Location (Join-Path $repoRoot "backend")
try {
    dotnet tool restore
    dotnet restore
} finally {
    Pop-Location
}

Write-Host "==> 3. Installing frontend npm dependencies..." -ForegroundColor Cyan
Push-Location (Join-Path $repoRoot "frontend")
try {
    npm ci
} finally {
    Pop-Location
}

Write-Host ""
Write-Host "Setup complete!" -ForegroundColor Green
Write-Host "Next steps:"
Write-Host "  1. Start PostgreSQL:  docker compose up -d   (or ensure local PostgreSQL 16 is running on port 5432)"
Write-Host "  2. Start Backend API: cd backend && dotnet run --project src/Presentation/CandidateSearch.API"
Write-Host "     (Migrations and 35 seed candidates apply automatically on first startup in Development.)"
Write-Host "  3. Start Frontend:    cd frontend && npm run dev"
Write-Host "  4. Login at http://localhost:5173 with tester@example.com / Password@123"
