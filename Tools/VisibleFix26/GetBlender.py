from pathlib import Path
import urllib.request,re,hashlib,zipfile,json
root=Path.cwd();assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
base='https://download.blender.org/release/Blender4.5/'
html=urllib.request.urlopen(base,timeout=30).read().decode()
names=sorted(set(re.findall(r'blender-(4\.5\.\d+)-windows-x64\.zip',html)),key=lambda v:tuple(map(int,v.split('.'))))
version=names[-1];name=f'blender-{version}-windows-x64.zip'
folder=root/'LocalTools'/'Blender';folder.mkdir(parents=True,exist_ok=True)
dest=folder/name
if not dest.exists():
 print('Downloading official portable',name,flush=True);urllib.request.urlretrieve(base+name,dest)
checks=urllib.request.urlopen(base+f'blender-{version}.sha256',timeout=30).read().decode()
line=next(x for x in checks.splitlines() if name in x)
actual=hashlib.sha256(dest.read_bytes()).hexdigest();assert actual==line.split()[0]
target=folder/f'blender-{version}-windows-x64'
assert str(target.resolve()).startswith(str((root/'LocalTools').resolve()))
if not (target/'blender.exe').exists():
 with zipfile.ZipFile(dest) as z:z.extractall(folder)
(folder/'verified.json').write_text(json.dumps({'url':base+name,'sha256':actual,'exe':str(target/'blender.exe')}),encoding='utf-8')
print('Verified portable',str(target/'blender.exe'),flush=True)
