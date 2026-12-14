param([Parameter(Mandatory=$true)][string]$Name)
$ErrorActionPreference='Stop'
if((Get-Location).Path-ne'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong project'}
if($Name -notmatch '^[a-zA-Z0-9-]+$'){throw 'Invalid name'}
$raw=& unity command test status --project-path 'C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS' --format json 2>$null
$data=($raw -join [Environment]::NewLine) | ConvertFrom-Json
if($data.status-ne'running'){
 $path=Join-Path (Get-Location) ('ProyectoRPGRTS/Logs/VisibleFix26/'+$Name+'.json')
 [IO.File]::WriteAllText($path,($raw -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
}
$data | Select-Object status,duration,summary | ConvertTo-Json -Depth 4 -Compress
$data.results | Where-Object status -eq Failed | Select-Object fullName,message | ConvertTo-Json -Compress
