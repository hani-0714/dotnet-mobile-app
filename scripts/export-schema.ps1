# Generates a schema-only SQL script from EF Core migrations (no data).
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")

$outDir = Join-Path (Get-Location) "database"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$outFile = Join-Path $outDir "cbt_db_schema.sql"

Write-Host "Generating schema-only SQL script..."
dotnet ef migrations script --idempotent `
    --project src/Cbt.Infrastructure `
    --startup-project src/Cbt.Api `
    -o $outFile

Write-Host "Schema script written to: $outFile"
