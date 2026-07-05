# Run Cbt.Api on https://localhost:7089 / http://localhost:5089
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")

$ports = @(7089, 5089)

Write-Host "Checking for processes on ports $($ports -join ', ')..."
foreach ($port in $ports) {
    $pids = netstat -ano | Select-String ":$port\s" | ForEach-Object {
        if ($_ -match '\s(\d+)\s*$') { [int]$Matches[1] }
    } | Sort-Object -Unique | Where-Object { $_ -ne 0 }

    foreach ($p in $pids) {
        $proc = Get-Process -Id $p -ErrorAction SilentlyContinue
        if ($proc) {
            Write-Host "  Killing $($proc.ProcessName) (PID $p) on port $port"
            Stop-Process -Id $p -Force
        }
    }
}

Get-Process -Name "Cbt.Api" -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "  Killing leftover Cbt.Api (PID $($_.Id))"
    Stop-Process -Id $_.Id -Force
}

Start-Sleep -Seconds 1

Write-Host "Building API..."
dotnet build src/Cbt.Api/Cbt.Api.csproj -v q
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

Write-Host "Starting API on https://localhost:7089 ..."
dotnet run --project src/Cbt.Api --no-build
