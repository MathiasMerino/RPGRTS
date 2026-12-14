param(
 [ValidateSet('Fresh','Resume','RacialResume')][string]$Mode='Fresh',
 [ValidateSet('elf_warrior','elf_monk','elf_mage','dwarf_warrior','dwarf_monk','dwarf_mage')][string]$Variant='elf_warrior'
)
$ErrorActionPreference='Stop'
if((Get-Location).Path-ne'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong project'}
$exe=Join-Path (Get-Location) 'Builds/Aethernia_FullPower26_R4/CronicasDeAethernia.exe'
$logs=Join-Path (Get-Location) 'ProyectoRPGRTS/Logs/VisibleFix26'
$build=Get-Content -LiteralPath (Join-Path $logs 'build-r4.json') -Raw | ConvertFrom-Json
if($build.result-ne'Succeeded'-or!(Test-Path -LiteralPath $exe)){throw 'R4 build must succeed first'}
$tag=if($Mode-eq'RacialResume'){'Race-'+$Variant}else{$Mode}
$folder=Join-Path $logs ('WindowsR4'+$tag)
$slot=Join-Path $logs 'WindowsR4Fresh/qa-chapter.json'
if(Test-Path -LiteralPath (Join-Path $folder 'launch.json')){throw 'Launch already recorded; inspect PID/result'}
if($Mode-eq'Resume'){
 if(!(Test-Path -LiteralPath $slot)){throw 'Fresh QA slot missing'}
 if(!(Get-Content -LiteralPath (Join-Path $logs 'WindowsR4Fresh/result.txt') -Raw).StartsWith('PASS')){throw 'Fresh QA must pass'}
}
New-Item -ItemType Directory -Path $folder -Force | Out-Null
if($Mode-eq'RacialResume'){
 $source=Join-Path $logs ('qa-'+$Variant.Replace('_','-')+'.json')
 $state=Get-Content -LiteralPath $source -Raw | ConvertFrom-Json
 $ids=$Variant.Split('_')
 if($state.RaceId-ne$ids[0]-or$state.ClassId-ne$ids[1]){throw 'Fixture identity mismatch'}
 $slot=Join-Path $folder 'qa-imported-editor-slot.json'
 Copy-Item -LiteralPath $source -Destination $slot
 [IO.File]::WriteAllText((Join-Path $folder 'fixture-source.txt'),$source,[Text.UTF8Encoding]::new($false))
}
$qaArgs=@('-aetherniaHiddenQa','-aetherniaWindows01Qa',('"'+$folder+'"'),'-aetherniaSave',('"'+$slot+'"'),'-logFile',('"'+(Join-Path $folder 'player.log')+'"'),'-screen-fullscreen','0','-screen-width','1920','-screen-height','1080')
if($Mode-ne'Fresh'){$qaArgs+='-demoResume'}
$p=Start-Process -FilePath $exe -ArgumentList $qaArgs -WorkingDirectory (Split-Path $exe) -WindowStyle Hidden -PassThru
$data=[ordered]@{pid=$p.Id;exe=$exe;slot=$slot;folder=$folder;startedUtc=[DateTime]::UtcNow.ToString('o');mode=$Mode;variant=if($Mode-eq'RacialResume'){$Variant}else{$null}}
$json=$data | ConvertTo-Json
[IO.File]::WriteAllText((Join-Path $folder 'launch.json'),$json,[Text.UTF8Encoding]::new($false))
$json
