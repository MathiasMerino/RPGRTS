from pathlib import Path
import json,shutil,zipfile,hashlib,struct
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
project=root/'ProyectoRPGRTS';logs=project/'Logs/Refinement11'
build=json.loads((logs/'windows-build.json').read_text(encoding='utf-8-sig'));assert build['result']=='Succeeded'
smoke=json.loads((logs/'windows-smoke-process.json').read_text(encoding='utf-8-sig'));assert smoke['exitCode']==0
qa=Path(smoke['folder']);result=(qa/'result.txt').read_text(encoding='utf-8-sig')
assert result.startswith('PASS'),'Native standalone checks did not pass'
observation=json.loads((qa/'world-v10-observation.json').read_text(encoding='utf-8-sig'));assert observation['regions'],'New region scenes not loaded in player'
folder=Path(build['output']).parent.resolve();assert folder.is_relative_to(root/'Builds')
exe=(folder/'Aethernia.exe').read_bytes();assert exe[:2]==b'MZ'
pe=struct.unpack_from('<I',exe,0x3c)[0];assert struct.unpack_from('<H',exe,pe+4)[0]==0x8664,'Not a Windows x64 executable'
for p in (root/'Tools/Refinement11/release').glob('*.txt'):
 dest=folder/p.name
 assert dest.parent==folder,'Unexpected release path'
 shutil.copy2(p,dest)
output=root/'Builds/Aethernia-Alfa-0.4-Candidata-Windows-x64.zip';assert not output.exists(),'Preserve existing package'
manifest=[]
with zipfile.ZipFile(output,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=5,allowZip64=True) as archive:
 for p in sorted(folder.rglob('*')):
  if not p.is_file():continue
  rel=p.relative_to(folder)
  if any('DoNotShip' in part or 'DontShip' in part for part in rel.parts):continue
  assert not p.is_symlink(),'No external file links'
  archive.write(p,'AetherniaAlfa04/'+str(rel).replace('\\','/'))
  manifest.append({'path':str(rel).replace('\\','/'),'bytes':p.stat().st_size})
with zipfile.ZipFile(output) as archive:assert archive.testzip() is None,'ZIP CRC failed'
sha=hashlib.file_digest(output.open('rb'),'sha256').hexdigest()
checks=sum(1 for line in result.splitlines()[1:] if line.strip())
report={'zip':str(output),'bytes':output.stat().st_size,'sha256':sha,'zipCRC':'PASS','x64':True,'files':len(manifest),'nativeChecks':checks,'nativeSmoke':str(qa),'observation':observation,'manifest':manifest}
(logs/'release-package.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
(root/'Builds/Aethernia-Alfa-0.4-Candidata-Windows-x64.zip.sha256.txt').write_text(sha+'  '+output.name+'\n',encoding='ascii')
print(json.dumps({k:v for k,v in report.items() if k not in ['manifest','observation']}))
