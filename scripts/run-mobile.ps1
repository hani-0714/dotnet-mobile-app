# Run Cbt.Mobile MAUI app (Windows). Starts the API automatically if not already running.
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")

function Test-ApiRunning {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5089/health" -UseBasicParsing -TimeoutSec 2
        return $response.StatusCode -eq 200
    } catch {
        return $false
    }
}

if (-not (Test-ApiRunning)) {
    Write-Host "API not running — starting it in a new window..."
    $apiScript = Join-Path $PSScriptRoot "run-api.ps1"
    Start-Process powershell -ArgumentList "-NoExit", "-File", "`"$apiScript`"" -WindowStyle Normal
    Write-Host "Waiting for API to start..."
    $ready = $false
    for ($i = 0; $i -lt 30; $i++) {
        Start-Sleep -Seconds 2
        if (Test-ApiRunning) { $ready = $true; break }
    }
    if (-not $ready) {
        Write-Warning "API did not respond within 60 seconds. Start it manually: .\scripts\run-api.ps1"
    } else {
        Write-Host "API is ready."
    }
} else {
    Write-Host "API already running."
}

Write-Host "Stopping any running Cbt.Mobile instances..."
Get-Process -Name "Cbt.Mobile" -ErrorAction SilentlyContinue | ForEach-Object {
    Write-Host "  Killing Cbt.Mobile (PID $($_.Id))"
    Stop-Process -Id $_.Id -Force
}

Start-Sleep -Seconds 1

Write-Host "Building mobile app..."
dotnet build src/Cbt.Mobile/Cbt.Mobile.csproj -f net10.0-windows10.0.19041.0 -v q
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$exe = Resolve-Path "src/Cbt.Mobile/bin/Debug/net10.0-windows10.0.19041.0/win-x64/Cbt.Mobile.exe"
Write-Host "Launching $exe"
Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -WindowStyle Normal

Write-Host "Done. Look for the 'Koperasi Tentera' window on your taskbar."
