param(
    [Parameter(Mandatory = $true)] [string]$Method,
    [switch]$Graphics,
    [string]$TestFilter = '',
    [ValidateRange(1, 90)] [int]$TimeoutMinutes = 25
)
# PRODUCTION 2.0: ejecuta un metodo de Editor (Aethernia.Editor...) o, con -Method Tests, pruebas EditMode filtradas.
# Una sola instancia por proyecto; no fuerza el cierre de Unity.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'ProyectoRPGRTS'
$version = [regex]::Match((Get-Content (Join-Path $project 'ProjectSettings/ProjectVersion.txt') -Raw), 'm_EditorVersion: (\S+)').Groups[1].Value
$editor = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
if (-not (Test-Path -LiteralPath $editor)) { throw "Unity $version no esta instalado." }
$lock = Join-Path $project 'Temp/UnityLockfile'
if (Test-Path -LiteralPath $lock) {
    try { $probe = [System.IO.File]::Open($lock, 'Open', 'ReadWrite', 'None'); $probe.Dispose() }
    catch { throw 'Unity mantiene bloqueado este proyecto.' }
}
$logs = Join-Path $project 'Logs'
New-Item -ItemType Directory -Path $logs -Force | Out-Null
$name = 'P2-' + ($Method -replace '[^A-Za-z0-9]', '_')
$log = Join-Path $logs "$name.log"
$result = Join-Path $logs "$name-results.xml"
$arguments = @('-batchmode', '-projectPath', ('"' + $project + '"'), '-logFile', ('"' + $log + '"'))
if (-not $Graphics) { $arguments += '-nographics' }
if ($Method -eq 'Tests') {
    $arguments += @('-runTests', '-testPlatform', 'EditMode', '-assemblyNames', 'Aethernia.Editor.Tests', '-testResults', ('"' + $result + '"'))
    if ($TestFilter) { $arguments += @('-testFilter', ('"' + $TestFilter + '"')) }
} else {
    $arguments += @('-quit', '-executeMethod', $Method)
}
$started = [DateTime]::UtcNow
$process = Start-Process -FilePath $editor -ArgumentList $arguments -WindowStyle Hidden -PassThru
if (-not $process.WaitForExit($TimeoutMinutes * 60000)) { throw "Unity sigue activo tras $TimeoutMinutes min (PID $($process.Id)). Log: $log" }
$process.Refresh()
$seconds = [int]([DateTime]::UtcNow - $started).TotalSeconds
if ($process.ExitCode -ne 0) {
    Select-String -LiteralPath $log -Pattern 'error CS\d+|Exception|P2_FAIL' | Select-Object -First 25 | ForEach-Object { $_.Line }
    throw "Unity termino con codigo $($process.ExitCode) en $seconds s. Log: $log"
}
if ($Method -eq 'Tests') {
    if (-not (Test-Path -LiteralPath $result) -or (Get-Item -LiteralPath $result).LastWriteTimeUtc -lt $started) { throw 'Sin resultados de prueba nuevos.' }
    [xml]$xml = Get-Content -LiteralPath $result -Raw
    $run = $xml.'test-run'
    Write-Output "TESTS total=$($run.total) passed=$($run.passed) failed=$($run.failed) skipped=$($run.skipped) result=$($run.result)"
    if ([int]$run.failed -gt 0) { $xml.SelectNodes('//test-case[@result="Failed"]') | Select-Object -First 15 | ForEach-Object { "FAIL " + $_.fullname } }
}
Select-String -LiteralPath $log -Pattern '^P2_' | ForEach-Object { $_.Line }
Write-Output "OK $Method en $seconds s. Log: $log"
