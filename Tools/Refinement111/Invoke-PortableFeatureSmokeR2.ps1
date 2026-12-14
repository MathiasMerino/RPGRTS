param([string]$Executable)
$ErrorActionPreference='Stop'
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if($workspace -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong workspace'}
$project=Join-Path $workspace 'ProyectoRPGRTS'
$build=Get-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-build-r2.json') -Raw | ConvertFrom-Json
if($build.result -ne 'Succeeded' -or $build.version -ne '0.4.2'){throw 'Successful V11.1 build required'}
$exe=$build.output
if($Executable){if((Get-FileHash -LiteralPath $Executable).Hash -ne (Get-FileHash -LiteralPath $exe).Hash){throw 'Unknown binary'};$exe=[IO.Path]::GetFullPath($Executable)}
$folder=Join-Path $project ('Logs/Refinement111/player-features-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder | Out-Null
foreach($file in @('advanced-input.json','advanced-gameplay.json')){Copy-Item -LiteralPath (Join-Path $project ('Logs/Refinement111/'+$file)) -Destination (Join-Path $folder $file)}
$arguments=@('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',('"'+(Join-Path $folder 'Player.log')+'"'),'-aetherniaV111Smoke',('"'+$folder+'"'))
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path -Parent $exe) -WindowStyle Hidden -PassThru
$receipt=@{pid=$process.Id;folder=$folder;exe=$exe;sha256=(Get-FileHash -LiteralPath $exe).Hash;started=(Get-Date).ToString('o');mode='actual standalone, batch with graphics'}
$receipt|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-features-portable-r2-process.json') -Encoding UTF8
Write-Output ('Started V11.1 standalone feature validation '+$process.Id)
$process.WaitForExit();$process.Refresh();$receipt.exitCode=$process.ExitCode;$receipt.completed=(Get-Date).ToString('o')
$receipt|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $project 'Logs/Refinement111/windows-features-portable-r2-process.json') -Encoding UTF8
if($process.ExitCode -ne 0){throw ('Standalone failed; retained evidence '+$folder)}
$result=Get-Content -LiteralPath (Join-Path $folder 'player-v111-result.json') -Raw | ConvertFrom-Json
Write-Output ('PASS '+$result.passed+' new/compatibility checks plus '+$result.existing.passed+' combat checks; '+$folder)
