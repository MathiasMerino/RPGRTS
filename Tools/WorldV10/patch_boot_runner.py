from pathlib import Path
p=Path('Tools/WorldV10/Invoke-PlayerSmoke.ps1');s=p.read_text(encoding='utf-8')
s=s.replace('param([string]$Executable)','param([string]$Executable,[string]$InputSave)')
s=s.replace("Copy-Item -LiteralPath (Join-Path $project 'Logs/WorldV10/continuous-campaign.json')",'''$sourceSave=Join-Path $project 'Logs/WorldV10/continuous-campaign.json'
if($InputSave){$sourceSave=[IO.Path]::GetFullPath($InputSave);if(-not $sourceSave.StartsWith((Join-Path $project 'Logs'),[StringComparison]::OrdinalIgnoreCase)){throw 'Not a QA save'}}
Copy-Item -LiteralPath $sourceSave''')
p.write_text(s,encoding='utf-8')
