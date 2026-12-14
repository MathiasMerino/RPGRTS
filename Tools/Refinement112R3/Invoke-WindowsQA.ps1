param([ValidateSet('New','Legacy')][string]$Mode='New',[string]$Executable,[string]$BuildReceipt='windows-build.json',[string]$ReceiptPrefix='')
$ErrorActionPreference='Stop'
$workspace=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if($workspace -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong workspace'}
$project=Join-Path $workspace 'ProyectoRPGRTS'
$build=Get-Content -LiteralPath (Join-Path $project ('Logs/Refinement112R3/'+$BuildReceipt)) -Raw|ConvertFrom-Json
if($build.result -ne 'Succeeded' -or $build.version -ne '0.4.4'){throw 'Successful V11.2 0.4.4 build required'}
$exe=[IO.Path]::GetFullPath($build.output)
if($Executable){$exe=[IO.Path]::GetFullPath($Executable);if(-not $exe.StartsWith((Join-Path $workspace 'Builds'),[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected binary path'}}
$key=$ReceiptPrefix+$(if($Executable){'portable-'+$Mode.ToLower()}else{$Mode.ToLower()})
$folder=Join-Path $project ('Logs/Refinement112R3/windows-'+$key+'-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder|Out-Null
$inputs=@{}
if($Mode -eq 'New'){$map=@{'blocked-input.json'='Logs/Refinement112/blocked-input.json';'advanced-gameplay.json'='Logs/Refinement111/advanced-gameplay.json'};$flag='-aetherniaV112Smoke'}
else{$map=@{'final-input.json'='Logs/Refinement111/continuous-final-save.json'};$flag='-aetherniaMasterV8Smoke'}
foreach($name in $map.Keys){$source=Join-Path $project $map[$name];$inputs[$name]=(Get-FileHash -LiteralPath $source).Hash;Copy-Item -LiteralPath $source -Destination (Join-Path $folder $name)}
$arguments=@('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',('"'+(Join-Path $folder 'Player.log')+'"'),$flag,('"'+$folder+'"'))
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path -Parent $exe) -WindowStyle Hidden -PassThru
$receipt=@{pid=$process.Id;folder=$folder;exe=$exe;version='0.4.4';mode=$Mode;started=(Get-Date).ToString('o');exeSHA256=(Get-FileHash -LiteralPath $exe).Hash;inputs=$inputs;graphics='batch with graphics; no nographics'}
$receiptPath=Join-Path $project ('Logs/Refinement112R3/windows-'+$key+'-process.json');$receipt|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $receiptPath -Encoding UTF8
Write-Output ('Started owned '+$Mode+' Windows QA PID '+$process.Id+'; '+$folder)
$deadline=(Get-Date).AddMinutes(12)
while(-not $process.HasExited){if((Get-Date) -gt $deadline){throw ('QA time limit; owned process '+$process.Id+' still running; inspect before retrying')};Start-Sleep -Seconds 2;$process.Refresh()}
$receipt.exitCode=$process.ExitCode;$receipt.completed=(Get-Date).ToString('o')
foreach($name in $inputs.Keys){if((Get-FileHash -LiteralPath (Join-Path $folder $name)).Hash -ne $inputs[$name]){throw ('Input modified '+$name)}}
$receipt.inputsUnchanged=$true;$receipt|ConvertTo-Json -Depth 6|Set-Content -LiteralPath $receiptPath -Encoding UTF8
if($process.ExitCode -ne 0){throw ('QA failed; retained '+$folder)}
if($Mode -eq 'New'){$result=Get-Content -LiteralPath (Join-Path $folder 'player-v112-result.json') -Raw|ConvertFrom-Json;if(-not $result.success){throw 'Incomplete checks'};Write-Output ('PASS Windows native checks; root '+$result.passed+', clue '+$result.clue.passed+', UI '+$result.ui.passed+', walls '+$result.walls.passed)}
else{Write-Output ((Get-Content -LiteralPath (Join-Path $folder 'result.txt') -TotalCount 1))}

