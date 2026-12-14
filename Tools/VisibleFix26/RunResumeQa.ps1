$ErrorActionPreference='Stop'
if((Get-Location).Path-ne'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong project'}
$cases=@('Resume','elf_warrior','elf_monk','elf_mage','dwarf_warrior','dwarf_monk','dwarf_mage')
foreach($case in $cases){
 $existing=Join-Path (Get-Location) ("ProyectoRPGRTS/Logs/VisibleFix26/WindowsR4"+$(if($case-eq"Resume"){"Resume"}else{"Race-"+$case})+"/result.txt")
 if((Test-Path -LiteralPath $existing)-and(Get-Content -LiteralPath $existing -Raw).StartsWith("PASS")){Write-Output "$case : previous completed PASS retained";continue}
 $raw=if($case-eq'Resume'){& "$PSScriptRoot/StartWindowsQa.ps1" -Mode Resume}else{& "$PSScriptRoot/StartWindowsQa.ps1" -Mode RacialResume -Variant $case}
 $run=$raw | ConvertFrom-Json
 $p=[Diagnostics.Process]::GetProcessById($run.pid)
 $null=$p.Handle
 $started=[DateTime]::UtcNow;$peak=0
 while(!$p.HasExited){
  if(([DateTime]::UtcNow-$started).TotalSeconds-gt 120){throw "QA still active: $case PID $($run.pid)"}
  $p.Refresh();$peak=[Math]::Max($peak,$p.WorkingSet64);Start-Sleep -Milliseconds 500
 }
 $p.WaitForExit()
 $record=[ordered]@{case=$case;pid=$run.pid;exitCode=$p.ExitCode;seconds=([DateTime]::UtcNow-$started).TotalSeconds;observedPeakWorkingSetMB=[Math]::Round($peak/1MB,1);context='Hidden Windows R4; isolated slot; resume fixture is not a complete campaign'}
 $record | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $run.folder 'process.json') -Encoding UTF8
 $result=Get-Content -LiteralPath (Join-Path $run.folder 'result.txt') -Raw
 Write-Output "$case : $result"
 if(!$result.StartsWith('PASS')-or($null-ne$p.ExitCode-and$p.ExitCode-ne 0)){throw "Native QA failed $case"}
}
