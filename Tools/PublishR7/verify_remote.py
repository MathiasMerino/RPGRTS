"""Read-only publication verification; no tokens or private save paths in receipts."""
from pathlib import Path
import subprocess,os,json,urllib.request,urllib.error
r=Path(__file__).resolve().parents[2];logs=r/'ProyectoRPGRTS/Logs/PublishR7'
x=subprocess.run(['git','credential','fill'],input='protocol=https\nhost=github.com\n\n',text=True,capture_output=True,env={**os.environ,'GIT_TERMINAL_PROMPT':'0','GCM_INTERACTIVE':'never'},timeout=30);secret=dict(v.split('=',1) for v in x.stdout.splitlines() if '=' in v)['password'];base='https://api.github.com/repos/MathiasMerino/RPGRTS';headers={'Authorization':'Bearer '+secret,'User-Agent':'Aethernia-publish-verify','Accept':'application/vnd.github+json'}
def get(ep):
 with urllib.request.urlopen(urllib.request.Request(base+ep,headers=headers),timeout=60) as response:return json.load(response)
sha=subprocess.check_output(['git','rev-parse','HEAD'],cwd=r,text=True).strip();d=get('/git/trees/'+sha+'?recursive=1');assert not d['truncated'];files={v['path']:v for v in d['tree'] if v['type']=='blob'}
local={v for v in subprocess.check_output(['git','ls-tree','-r','--name-only','-z',sha],cwd=r).decode().split('\0') if v};assert local==set(files),'Remote tree differs'
paths=['ProyectoRPGRTS/Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity','ProyectoRPGRTS/Assets/03_Scripts/Runtime/World/WorldOperations.cs','ProyectoRPGRTS/Assets/LocalOnly/Tripo/WarriorHuman.meta','Docs/VALIDACION_R7.json'];assert all(v in files for v in paths)
assert not any(v.startswith(('LocalBackups/','LocalProduction/','PARA_COMPARTIR/','ProyectoRPGRTS/Assets/LocalOnly/E17/','ProyectoRPGRTS/Assets/ThirdParty/VisualWorld06/')) for v in files)
assert all(get('/branches/'+b)['commit']['sha']==sha for b in ['main','dev']);repo=get('');assert repo['default_branch']=='main'
result={'remoteFiles':len(files),'treeComplete':True,'exactLocalTree':True,'mainScene':True,'productionTripo':True,'protectedExcluded':True,'commit':sha,'mainDevSynchronized':True,'defaultBranch':'main'}
try:
 d=get('/git/ref/tags/v0.5.2-r7');result['tagObject']=d['object']['sha']
except urllib.error.HTTPError as e:
 if e.code!=404:raise
 result['tagObject']=None
(logs/'remote-tree.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result))
