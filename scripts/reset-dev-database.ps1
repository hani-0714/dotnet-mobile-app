# DEV ONLY — drops and recreates schema. Never run on client/production data.
param(
    [string]$ConnectionString = "Server=localhost;Database=cbt_db;Trusted_Connection=True;TrustServerCertificate=True;"
)

Write-Warning "This script will DROP all tables in cbt_db. Press Ctrl+C to cancel."
Start-Sleep -Seconds 3

dotnet ef database drop --force --project src/Cbt.Infrastructure --startup-project src/Cbt.Api --connection $ConnectionString
dotnet ef database update --project src/Cbt.Infrastructure --startup-project src/Cbt.Api --connection $ConnectionString

Write-Host "Database reset complete."
