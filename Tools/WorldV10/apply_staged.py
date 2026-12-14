import pathlib,shutil,json,hashlib,subprocess
root=pathlib.Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve()
assert pathlib.Path.cwd().resolve()==root
if shutil.disk_usage(root).free<8*1024**3:raise RuntimeError('Free at least 8 GiB and dismiss the Unity low-disk dialog before resuming.')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
manifest=json.loads((root/'Tools/WorldV10/Staged/manifest.json').read_text(encoding='utf-8'))
for e in manifest:
 target=(root/e['target']).resolve();stage=(root/e['staged']).resolve()
 if not target.is_relative_to(root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime') or not stage.is_relative_to(root/'Tools/WorldV10/Staged'):raise ValueError('Unsafe target')
 assert sha(stage)==e['prepared'],'Prepared file changed: review before applying'
 if e['baseline']:assert target.exists() and sha(target)==e['baseline'],'User/Claude edits found: reconcile '+e['target']
 else:assert not target.exists(),'New target already exists: '+e['target']
existing=[e['target'] for e in manifest if e['baseline']]
subprocess.run(['python','Tools/aeth-local.py','backup',*existing],check=True,cwd=root)
for e in manifest:
 target=root/e['target'];stage=root/e['staged'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(stage,target)
 meta=stage.with_suffix(stage.suffix+'.meta')
 if meta.exists():shutil.copy2(meta,target.with_suffix(target.suffix+'.meta'))
print('Prepared integration applied with fresh backups. Compile via the existing Unity Editor, then run AuthorRegions once.')
