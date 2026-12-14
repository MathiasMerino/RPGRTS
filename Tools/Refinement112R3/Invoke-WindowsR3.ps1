param([string]$Executable,[string]$ReceiptPrefix='')
$ErrorActionPreference='Stop'
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if($workspace -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong workspace'}
$project=Join-Path $workspace 'ProyectoRPGRTS'
$build=Get-Content -LiteralPath (Join-Path $project 'Logs/Refinement112R3/windows-build.json') -Raw|ConvertFrom-Json
if($build.result -ne 'Succeeded' -or $build.version -ne '0.4.4'){throw 'Successful0.4.4 required'}
$exe=$build.output;if($Executable){$exe=[IO.Path]::GetFullPath($Executable);if(-not $exe.StartsWith((Join-Path $workspace 'Builds'),[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected binary path'}}
$folder=Join-Path $project ('Logs/Refinement112R3/windows-'+$ReceiptPrefix+'r3-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder|Out-Null
$source=Join-Path $project 'Logs/Refinement112R3/convoy-input.json';$hash=(Get-FileHash -LiteralPath $source).Hash
Copy-Item -LiteralPath $source -Destination (Join-Path $folder 'convoy-input.json')
$arguments=@('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',('"'+(Join-Path $folder 'Player.log')+'"'),'-aetherniaV112R3Smoke',('"'+$folder+'"'))
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path -Parent $exe) -WindowStyle Hidden -PassThru
$receipt=@{pid=$process.Id;folder=$folder;exe=$exe;version='0.4.4';started=(Get-Date).ToString('o');exeSHA256=(Get-FileHash -LiteralPath $exe).Hash;inputSHA256=$hash;graphics='batch with graphics; no nographics'}
$receiptPath=Join-Path $project ('Logs/Refinement112R3/windows-'+$ReceiptPrefix+'r3-process.json');$receipt|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $receiptPath -Encoding UTF8
Write-Output ('Started owned Windows R3 '+$process.Id)
$deadline=(Get-Date).AddMinutes(6)
while(-not $process.HasExited){if((Get-Date) -gt $deadline){throw 'Owned QA timed out; inspect before retry'};Start-Sleep -Seconds 2;$process.Refresh()}
$receipt.exitCode=$process.ExitCode;$receipt.completed=(Get-Date).ToString('o');$receipt.inputUnchanged=((Get-FileHash -LiteralPath $source).Hash -eq $hash -and (Get-FileHash -LiteralPath (Join-Path $folder 'convoy-input.json')).Hash -eq $hash);$receipt|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $receiptPath -Encoding UTF8
if($process.ExitCode -ne 0 -or -not $receipt.inputUnchanged){throw ('R3 QA failed; retained '+$folder)}
$r=Get-Content -LiteralPath (Join-Path $folder 'player-r3-result.json') -Raw|ConvertFrom-Json
if(-not $r.success -or -not $r.assault.success -or -not $r.paths.success){throw 'Incomplete R3 checks'}
Write-Output ('PASS Windows R3: assault '+$r.assault.passed+', paths '+$r.paths.passed+'; '+$folder)
