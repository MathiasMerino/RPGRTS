param([string]$Build='Builds/AetherniaAlpha052WindowsR3',[string]$Receipt='r3')
$ErrorActionPreference='Stop'
if ((Get-Location).Path -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME') { throw 'Wrong workspace' }
$root=(Get-Location).Path
$exe=Join-Path $root ($Build+'/Aethernia.exe')
if(-not(Test-Path -LiteralPath $exe)){throw 'Missing executable'}
$qa=Join-Path $root ('ProyectoRPGRTS/Logs/Tutorial122/Windows-'+$Receipt+'-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
$inputs=Join-Path $qa 'Logs/Refinement112R3'
New-Item -ItemType Directory -Path $inputs|Out-Null
$r2=Get-Content (Join-Path $root 'ProyectoRPGRTS/Logs/Tutorial122/windows-r2-process.json') -Raw|ConvertFrom-Json
$chapterSource=Join-Path $r2.qa 'Logs/Tutorial122/new-warrior.json'
$chapterHash=(Get-FileHash -LiteralPath $chapterSource).Hash
$chapterFolder=Join-Path $qa 'Logs/Tutorial122';New-Item -ItemType Directory -Path $chapterFolder|Out-Null
Copy-Item -LiteralPath $chapterSource -Destination (Join-Path $chapterFolder 'new-warrior.json')
$source=Join-Path $root 'ProyectoRPGRTS/Logs/Refinement112R3/assault-working.json'
$before=(Get-FileHash -LiteralPath $source).Hash
$convoySource=Join-Path $root 'ProyectoRPGRTS/Logs/Refinement112R3/convoy-input.json'
$convoyHash=(Get-FileHash -LiteralPath $convoySource).Hash
Copy-Item -LiteralPath $convoySource -Destination (Join-Path $inputs 'convoy-input.json')
Copy-Item -LiteralPath $source -Destination (Join-Path $inputs 'assault-working.json')
$info=[System.Diagnostics.ProcessStartInfo]::new()
$info.FileName=$exe;$info.WorkingDirectory=$qa;$info.UseShellExecute=$false;$info.CreateNoWindow=$true
foreach($argument in @('-batchmode','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',(Join-Path $qa 'Player.log'),'-aetherniaSave',(Join-Path $qa 'bootstrap.json'),'-aetherniaTutorial122Smoke',$qa,'-aetherniaTutorial122Focused')){$info.ArgumentList.Add($argument)}
$process=[System.Diagnostics.Process]::Start($info)
$receiptPath=Join-Path $root ('ProyectoRPGRTS/Logs/Tutorial122/windows-'+$Receipt+'-process.json')
$data=@{pid=$process.Id;exe=$exe;qa=$qa;started=(Get-Date).ToString('o');inputSHA256=$before;exeSHA256=(Get-FileHash -LiteralPath $exe).Hash;graphics='batch with graphics, no nographics'}
$data|ConvertTo-Json|Set-Content -LiteralPath $receiptPath
Write-Output ('Started owned V12 Windows process '+$process.Id+'; '+$qa)
$deadline=(Get-Date).AddMinutes(20)
while(-not $process.HasExited){if((Get-Date) -gt $deadline){throw 'Owned QA timed out; inspect before retry'};Start-Sleep -Seconds 2;$process.Refresh()}
$data.chapterUnchanged=((Get-FileHash -LiteralPath $chapterSource).Hash -eq $chapterHash);$data.convoyUnchanged=((Get-FileHash -LiteralPath $convoySource).Hash -eq $convoyHash);$data.exitCode=$process.ExitCode;$data.completed=(Get-Date).ToString('o');$data.inputUnchanged=((Get-FileHash -LiteralPath $source).Hash -eq $before -and (Get-FileHash -LiteralPath (Join-Path $inputs 'assault-working.json')).Hash -eq $before)
$data|ConvertTo-Json|Set-Content -LiteralPath $receiptPath
if($process.ExitCode -ne 0 -or -not $data.inputUnchanged -or -not $data.convoyUnchanged -or -not $data.chapterUnchanged){throw ('Windows V12 failure retained: '+$qa)}
$result=Get-Content -LiteralPath (Join-Path $qa 'Logs/Tutorial122/windows-result.json') -Raw|ConvertFrom-Json
if(-not $result.success){throw 'Incomplete V12 QA'}
Write-Output ('PASS Windows0.5.2 R3 focused: core '+$result.core.passed+', preparation '+$result.preparation.passed+', guide '+$result.guidance.success)
