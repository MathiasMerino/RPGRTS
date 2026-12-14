param([string]$ResumeFrom='', [string]$BuildFolder='Aethernia_Kingdom_08_R4')
$ErrorActionPreference='Stop'
if((Get-Location).Path-ne'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong project'}
$root=(Get-Location).Path
if($BuildFolder-notmatch'^Aethernia_Kingdom_08(_R[234])?$'){throw 'Unexpected build folder'}
$exe=Join-Path $root ('Builds\'+$BuildFolder+'\CronicasDeAethernia.exe')
if(-not(Test-Path -LiteralPath $exe)){throw 'Missing executable'}
$qa=Join-Path $root ('ProyectoRPGRTS\Logs\KingdomManagement08\Player-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')+'-'+[Guid]::NewGuid().ToString('N').Substring(0,6))
New-Item -ItemType Directory -Path $qa | Out-Null
$slot=Join-Path $qa 'qa-slot.json'
if($ResumeFrom){Copy-Item -LiteralPath $ResumeFrom -Destination $slot;[IO.File]::WriteAllText((Join-Path $qa 'fixture-source.txt'),[IO.Path]::GetFullPath($ResumeFrom))}
$arguments=@('-aetherniaHiddenQa','-aetherniaSave',('"'+$slot+'"'),'-aetherniaWindows01Qa',('"'+$qa+'"'),'-screen-fullscreen','0','-screen-width','1920','-screen-height','1080','-logFile',('"'+(Join-Path $qa 'Player.log')+'"'))
if($ResumeFrom){$arguments+='-demoResume'}
$started=[DateTime]::UtcNow
# Background release-player QA, isolated slot; never a second Unity Editor.
$process=Start-Process -FilePath $exe -ArgumentList $arguments -WorkingDirectory (Split-Path $exe) -WindowStyle Hidden -PassThru
Write-Output "WINDOWS01_RUNNING pid=$($process.Id) evidence=$qa"
$peak=0;$menuSeconds=$null
while(-not $process.HasExited){
  if(([DateTime]::UtcNow-$started).TotalMinutes-gt 15){throw "QA still running: PID $($process.Id); preserve log $qa"}
  $process.Refresh();$peak=[Math]::Max($peak,$process.WorkingSet64)
  if($null-eq $menuSeconds-and(Test-Path -LiteralPath (Join-Path $qa '00-menu.png'))){$menuSeconds=([DateTime]::UtcNow-$started).TotalSeconds}
  Start-Sleep -Milliseconds 500
}
$process.WaitForExit()
$record=[ordered]@{exe=$exe;pid=$process.Id;exitCode=$process.ExitCode;seconds=([DateTime]::UtcNow-$started).TotalSeconds;menuCaptureSeconds=$menuSeconds;observedPeakWorkingSetMB=[Math]::Round($peak/1MB,1);evidence=$qa;resumeFixture=$ResumeFrom;context='Hidden Windows x64 player; isolated QA save/preferences; automatic input and gameplay actions'}
$record | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $qa 'process.json') -Encoding UTF8
$record | ConvertTo-Json -Compress
$resultFile=Join-Path $qa 'result.txt'
if(-not(Test-Path -LiteralPath $resultFile)){throw 'Player exited without a QA result'} 
$outcome=Get-Content -LiteralPath $resultFile -Raw
Write-Output $outcome
if(-not $outcome.StartsWith('PASS')){exit 1}
if($process.ExitCode-ne 0){exit 1}
