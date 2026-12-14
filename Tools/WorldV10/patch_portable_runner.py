from pathlib import Path
p=Path('Tools/WorldV10/Invoke-PlayerSmoke.ps1');s=p.read_text(encoding='utf-8')
s='param([string]$Executable)\n'+s
s=s.replace('$exe=[IO.Path]::GetFullPath($build.output)','$exe=[IO.Path]::GetFullPath($build.output)\nif($Executable){if((Get-FileHash -LiteralPath $Executable).Hash -ne (Get-FileHash -LiteralPath $exe).Hash){throw "Unknown binary"};$exe=[IO.Path]::GetFullPath($Executable)}')
s=s.replace("(Join-Path $workspace 'Builds/AetherniaAlpha03Windows')","(Join-Path $workspace 'Builds')")
p.write_text(s,encoding='utf-8')
