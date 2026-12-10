param(
    [int]$Puerto = 8099
)

$ErrorActionPreference = "Stop"

$iis = "C:\Program Files\IIS Express\iisexpress.exe"
if (-not (Test-Path $iis)) {
    Write-Host "No encontre IIS Express. Instala Visual Studio con la carga ASP.NET o ajusta la ruta." -ForegroundColor Red
    exit 1
}

$raiz = Join-Path $PSScriptRoot "WebPanel"
if (-not (Test-Path (Join-Path $raiz "Web.config"))) {
    Write-Host "No encuentro $raiz\Web.config. Ejecuta el script desde la raiz del repo." -ForegroundColor Red
    exit 1
}

$escuchando = Get-NetTCPConnection -LocalPort $Puerto -State Listen -ErrorAction SilentlyContinue
if (-not $escuchando) {
    Write-Host "Levantando IIS Express en el puerto $Puerto..." -ForegroundColor Cyan
    Start-Process -FilePath $iis -ArgumentList "/path:`"$raiz`" /port:$Puerto /systray:false"
    Start-Sleep -Seconds 3
} else {
    Write-Host "El puerto $Puerto ya esta escuchando; reutilizo ese sitio." -ForegroundColor Yellow
}

Write-Host "Abriendo http://localhost:$Puerto/" -ForegroundColor Green
Start-Process "http://localhost:$Puerto/"
