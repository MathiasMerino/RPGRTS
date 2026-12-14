param()
$ErrorActionPreference='Stop'
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if ($workspace -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME') { throw 'Wrong workspace' }
$project=Join-Path $workspace 'ProyectoRPGRTS'
$exe=$null
$build=Get-Content -LiteralPath (Join-Path $project 'Logs/Refinement09/windows-build.json') -Raw | ConvertFrom-Json
$exe=[IO.Path]::GetFullPath($build.output)
if (-not $exe.StartsWith((Join-Path $workspace 'Builds'),[StringComparison]::OrdinalIgnoreCase)) { throw 'Unexpected build location' }
if ($build.result -ne 'Succeeded' -or -not (Test-Path -LiteralPath $exe)) { throw 'Build not complete' }
$arc=Get-Content -LiteralPath (Join-Path $project 'Logs/MasterV8/arc45-latest.json') -Raw | ConvertFrom-Json
if (-not $arc.passed) { throw 'Actual IV/V result required' }
$source=[IO.Path]::GetFullPath((Join-Path $project ($arc.folder+'/campaign.json')))
$logs=[IO.Path]::GetFullPath((Join-Path $project 'Logs'))+[IO.Path]::DirectorySeparatorChar
if (-not $source.StartsWith($logs,[StringComparison]::OrdinalIgnoreCase)) { throw 'Unexpected QA save source' }
$directory=Join-Path $project ('Logs/Refinement09/WindowsSmoke-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $directory | Out-Null
Copy-Item -LiteralPath $source -Destination (Join-Path $directory 'final-input.json')
$arguments=@('-screen-fullscreen','0','-screen-width','1366','-screen-height','768','-logFile',('"'+(Join-Path $directory 'Player.log')+'"'),'-aetherniaMasterV8Smoke',('"'+$directory+'"'))
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path -Parent $exe) -WindowStyle Hidden -PassThru
$receipt=@{pid=$process.Id;folder=$directory;exe=$exe;started=(Get-Date).ToString('o')}
$json=$receipt|ConvertTo-Json
$json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement09/windows-smoke-process.json') -Encoding UTF8
$json

if ($process.WaitForExit(55000)) {
    $process.Refresh()
    $receipt.exitCode=$process.ExitCode
    $receipt.completed=(Get-Date).ToString('o')
    $receipt|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement09/windows-smoke-process.json') -Encoding UTF8
    Write-Output ('nativeExitCode='+$process.ExitCode)
}
