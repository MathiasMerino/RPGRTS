$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
if((Get-Location).Path -ne $root -or $root -ne 'C:\Users\Mathy\Desktop\PROYECTO GAME'){throw 'Wrong workspace'}
$qaRoot=[IO.Path]::GetFullPath((Join-Path $root 'Builds/AetherniaInstallerQA044R2'))
$reject=[IO.Path]::GetFullPath((Join-Path $root 'Builds/AetherniaInstallerReject044R2'))
$installer=Join-Path $root 'PARA_COMPARTIR/Instalar_Aethernia_0.4.4_Windows.exe'
$reg='HKCU:/Software/Microsoft/Windows/CurrentVersion/Uninstall/AetherniaAlpha044_QA'
$productionReg='HKCU:/Software/Microsoft/Windows/CurrentVersion/Uninstall/AetherniaAlpha'
$group=Join-Path ([Environment]::GetFolderPath('Programs')) 'Aethernia Alfa QA 044'
$folder=Join-Path $root ('ProyectoRPGRTS/Logs/Installer044/qa-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $folder|Out-Null
$checks=[System.Collections.Generic.List[string]]::new()
function Assert([bool]$ok,[string]$label){if(-not $ok){throw $label};$checks.Add($label)}
function RegSnapshot {if(Test-Path $productionReg){return (Get-ItemProperty -LiteralPath $productionReg | Select-Object * -ExcludeProperty PSPath,PSParentPath,PSChildName,PSDrive,PSProvider | ConvertTo-Json -Compress)};return 'absent'}
$baseline=RegSnapshot
try{
 Assert (Test-Path -LiteralPath $installer) 'Installer exists'
 Assert ($qaRoot.StartsWith((Join-Path $root 'Builds')+'\',[StringComparison]::OrdinalIgnoreCase)) 'Resolved QA install target stays inside workspace Builds'
 Assert (-not (Test-Path $qaRoot) -and -not (Test-Path $reject) -and -not (Test-Path $reg) -and -not (Test-Path $group)) 'No existing QA installation or unrelated entries overwritten'
 $snapshot=Join-Path $folder 'saves-before.json';$saveCount=python Tools/Installer/verify_installer.py snapshot $snapshot;if($LASTEXITCODE -ne 0){throw 'Save snapshot failed'}
 New-Item -ItemType Directory -Path $reject|Out-Null
 [IO.File]::WriteAllText((Join-Path $reject 'personal.txt'),'Installer must preserve this file')
 $bad=Start-Process -FilePath $installer -ArgumentList ('/S /QA /D='+$reject) -WindowStyle Hidden -PassThru -Wait
 Assert ($bad.ExitCode -eq 2) 'Installer rejects unrelated nonempty directory'
 Assert ((Get-ChildItem -LiteralPath $reject -File).Count -eq 1 -and -not (Test-Path $reg)) 'Rejected installation preserves personal file and creates no registration'
 Write-Output 'PASS rejection safety; installing isolated QA copy'
 $setup=Start-Process -FilePath $installer -ArgumentList ('/S /QA /D='+$qaRoot) -WindowStyle Hidden -PassThru -Wait
 Assert ($setup.ExitCode -eq 0) 'Silent per-user installation completes'
 $payload=python Tools/Installer/verify_installer.py payload $qaRoot;if($LASTEXITCODE -ne 0){throw 'Installed payload SHA mismatch'}
 Assert ((($payload|ConvertFrom-Json).verifiedFiles) -eq 212) 'All212 game payload files match SHA256'
 $registered=Get-ItemProperty -LiteralPath $reg
 Assert ($registered.InstallLocation -eq $qaRoot -and $registered.DisplayVersion -eq '0.4.4') 'Windows uninstall entry records actual installation and version'
 Assert ($registered.UninstallString -eq ('"'+(Join-Path $qaRoot 'Desinstalar_Aethernia.exe')+'"')) 'Uninstall command has correctly quoted executable path'
 $shell=New-Object -ComObject WScript.Shell
 $link=$shell.CreateShortcut((Join-Path $group 'Aethernia.lnk'))
 Assert ($link.TargetPath -eq (Join-Path $qaRoot 'Aethernia.exe')) 'Start menu shortcut targets installed game'
 Assert ($link.WorkingDirectory -eq $qaRoot) 'Game shortcut uses correct working directory'
 Write-Output 'PASS installation,212SHA,registration and shortcut; starting installed game'
 & Tools/Refinement112R3/Invoke-WindowsQA.ps1 -Mode Legacy -Executable (Join-Path $qaRoot 'Aethernia.exe') -ReceiptPrefix 'installer-'
 if($LASTEXITCODE -ne 0){throw 'Installed game smoke failed'}
 $smoke=Get-Content ProyectoRPGRTS/Logs/Refinement112R3/windows-installer-portable-legacy-process.json -Raw|ConvertFrom-Json
 Assert ($smoke.exitCode -eq 0 -and $smoke.inputsUnchanged) 'Installed executable passes native193checks with immutable QA input'
 [IO.File]::WriteAllText((Join-Path $qaRoot 'conservar-archivo-usuario.txt'),'Keep user-added root file')
 [IO.File]::WriteAllText((Join-Path $qaRoot 'Aethernia_Data/conservar-archivo-usuario.txt'),'Keep user-added nested file')
 Assert ((Get-Content -LiteralPath (Join-Path $qaRoot '.aethernia-install.ini') -Raw) -match 'aethernia-alpha-15c21a7c') 'Owned installation identity verified before uninstall'
 $resolved=(Resolve-Path -LiteralPath $qaRoot).Path
 Assert ($resolved -eq (Join-Path $root 'Builds\AetherniaInstallerQA044R2')) 'Resolved uninstall target checked inside intended workspace'
 $un=Start-Process -FilePath (Join-Path $qaRoot 'Desinstalar_Aethernia.exe') -ArgumentList '/S' -WorkingDirectory $env:TEMP -WindowStyle Hidden -PassThru -Wait
 $end=(Get-Date).AddSeconds(60)
 while(((Test-Path (Join-Path $qaRoot 'Aethernia.exe')) -or (Test-Path (Join-Path $qaRoot 'Desinstalar_Aethernia.exe')) -or (Test-Path $reg)) -and (Get-Date) -lt $end){Start-Sleep -Seconds 1}
 $rows=Get-Content Tools/Installer/payload.json -Raw|ConvertFrom-Json
 Assert (-not ($rows|Where-Object {Test-Path -LiteralPath (Join-Path $qaRoot $_.path)})) 'Uninstaller removes all installed game files'
 Assert (-not (Test-Path $reg) -and -not (Test-Path $group) -and -not (Test-Path (Join-Path $qaRoot 'Desinstalar_Aethernia.exe'))) 'Uninstaller removes its registration,shortcuts and executable'
 Assert (([IO.File]::ReadAllText((Join-Path $qaRoot 'conservar-archivo-usuario.txt'))) -eq 'Keep user-added root file') 'Uninstaller preserves user-added root file'
 Assert (([IO.File]::ReadAllText((Join-Path $qaRoot 'Aethernia_Data/conservar-archivo-usuario.txt'))) -eq 'Keep user-added nested file') 'Uninstaller preserves user-added nested file'
 $saves=python Tools/Installer/verify_installer.py saves $snapshot;if($LASTEXITCODE -ne 0){throw 'User saves changed'}
 Assert ((RegSnapshot) -eq $baseline) 'Production installation registration unchanged'
 $result=@{success=$true;checks=$checks;passed=$checks.Count;payload=($payload|ConvertFrom-Json);saves=($saves|ConvertFrom-Json);nativeGameChecks=193;installer=$installer;sha256=(Get-FileHash -LiteralPath $installer).Hash;bytes=(Get-Item -LiteralPath $installer).Length;qaRoot=$qaRoot;limits='Actual silent per-user install,negative directory safety test,212payload SHA,registered shortcut and uninstall,installed Windows native193checks,preservation of user-added files and original saves. No visual wizard or code signing certification.'}
 $result|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $folder 'result.json') -Encoding UTF8
 $result|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $root 'ProyectoRPGRTS/Logs/Installer044/result.json') -Encoding UTF8
 Write-Output ('PASS installer QA: '+$checks.Count+' checks; '+$folder)
}catch{
 @{success=$false;checks=$checks;error=$_.ToString();qaRoot=$qaRoot}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $folder 'failure.json') -Encoding UTF8
 throw
}
