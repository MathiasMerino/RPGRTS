param([string]$Build='PARA_COMPARTIR/Aethernia_0.5.2_Windows')
$ErrorActionPreference='Stop'
if ((Get-Location).Path -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME') { throw 'Wrong workspace' }
$root=(Get-Location).Path;$exe=Join-Path $root ($Build+'/Aethernia.exe')
if(-not(Test-Path -LiteralPath $exe)){throw 'Missing binary'}
$qa=Join-Path $root ('ProyectoRPGRTS/Logs/Tutorial122/Portable-legacy-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $qa|Out-Null
$source=Join-Path $root 'ProyectoRPGRTS/Logs/Refinement111/continuous-final-save.json';$hash=(Get-FileHash -LiteralPath $source).Hash
Copy-Item -LiteralPath $source -Destination (Join-Path $qa 'final-input.json')
$info=[Diagnostics.ProcessStartInfo]::new();$info.FileName=$exe;$info.WorkingDirectory=$qa;$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($item in @('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',(Join-Path $qa 'Player.log'),'-aetherniaSave',(Join-Path $qa 'bootstrap.json'),'-aetherniaMasterV8Smoke',$qa)){$info.ArgumentList.Add($item)}
$p=[Diagnostics.Process]::Start($info);$receipt=Join-Path $root 'ProyectoRPGRTS/Logs/Tutorial122/windows-portable-legacy-process.json'
$data=@{pid=$p.Id;qa=$qa;exe=$exe;inputSHA256=$hash;started=(Get-Date).ToString('o')};$data|ConvertTo-Json|Set-Content -LiteralPath $receipt
Write-Output ('Started owned portable regression '+$p.Id)
$until=(Get-Date).AddMinutes(10)
while(-not $p.HasExited){if((Get-Date) -gt $until){throw 'Owned regression timed out'};Start-Sleep -Seconds 2;$p.Refresh()}
$data.exitCode=$p.ExitCode;$data.completed=(Get-Date).ToString('o');$data.inputUnchanged=((Get-FileHash -LiteralPath $source).Hash -eq $hash -and (Get-FileHash -LiteralPath (Join-Path $qa 'final-input.json')).Hash -eq $hash);$data|ConvertTo-Json|Set-Content -LiteralPath $receipt
$result=Get-Content -LiteralPath (Join-Path $qa 'result.txt') -TotalCount 1
if($p.ExitCode -ne 0 -or -not $data.inputUnchanged -or $result -notlike 'PASS *'){throw ('Portable regression failed '+$qa)}
Write-Output $result
