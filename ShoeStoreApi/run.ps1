# Run the ShoeStoreApi using PowerShell without loading user profile
param(
    [string]$Url = "http://localhost:5000"
)

$proj = Join-Path $PSScriptRoot 'ShoeStoreApi.csproj'
Write-Host "Starting ShoeStoreApi (no profile) on $Url..." -ForegroundColor Green
powershell -NoProfile -Command "dotnet run --project \"$proj\" --urls $Url"
