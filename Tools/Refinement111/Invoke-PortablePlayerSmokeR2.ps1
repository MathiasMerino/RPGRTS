param([string]$Executable,[string]$InputSave)
$ErrorActionPreference='Stop'
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if($workspace -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong workspace'}
$project=Join-Path $workspace 'ProyectoRPGRTS'
$build=Get-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-build-r2.json') -Raw | ConvertFrom-Json
if($build.result -ne 'Succeeded'){throw 'Successful current build required'}
$exe=[IO.Path]::GetFullPath($build.output)
if($Executable){if((Get-FileHash -LiteralPath $Executable).Hash -ne (Get-FileHash -LiteralPath $exe).Hash){throw "Unknown binary"};$exe=[IO.Path]::GetFullPath($Executable)}
if(-not $exe.StartsWith((Join-Path $workspace 'Builds'),[StringComparison]::OrdinalIgnoreCase)){throw 'Wrong output'}
$directory=Join-Path $project ('Logs/Refinement111/player-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $directory | Out-Null
$sourceSave=Join-Path $project 'Logs/Refinement111/continuous-final-save.json'
if($InputSave){$sourceSave=[IO.Path]::GetFullPath($InputSave);if(-not $sourceSave.StartsWith((Join-Path $project 'Logs'),[StringComparison]::OrdinalIgnoreCase)){throw 'Not a QA save'}}
Copy-Item -LiteralPath $sourceSave -Destination (Join-Path $directory 'final-input.json')
$arguments=@('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',('"'+(Join-Path $directory 'Player.log')+'"'),'-aetherniaMasterV8Smoke',('"'+$directory+'"'))
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path -Parent $exe) -WindowStyle Hidden -PassThru
$receipt=@{pid=$process.Id;folder=$directory;exe=$exe;started=(Get-Date).ToString('o');mode='batch with graphics, no nographics; actual standalone smoke'}
$receipt|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-smoke-portable-r2-process.json') -Encoding UTF8
Write-Output ('Started standalone QA PID '+$process.Id)
$process.WaitForExit()
$process.Refresh()
$receipt.exitCode=$process.ExitCode;$receipt.completed=(Get-Date).ToString('o')
$receipt|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-smoke-portable-r2-process.json') -Encoding UTF8
Write-Output ('Native exit code '+$process.ExitCode)
if($process.ExitCode -ne 0){throw 'Native player validation failed; inspect retained Player.log/result.txt'}
