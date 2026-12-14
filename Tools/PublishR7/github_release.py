"""Publish the approved Windows ZIP using existing Git Credential Manager auth only."""
from pathlib import Path
import argparse,subprocess,os,json,urllib.request,urllib.parse,urllib.error,hashlib,time
p=argparse.ArgumentParser();p.add_argument('mode',choices=['prepare','publish','verify']);a=p.parse_args()
r=Path(__file__).resolve().parents[2];assert str(r)==r'C:\Users\Mathy\Desktop\PROYECTO GAME'
logs=r/'ProyectoRPGRTS/Logs/PublishR7';logs.mkdir(exist_ok=True);receipt=logs/'github-release.json';tag='v0.5.2-r7';api='https://api.github.com/repos/MathiasMerino/RPGRTS'
credential=subprocess.run(['git','credential','fill'],input='protocol=https\nhost=github.com\n\n',text=True,capture_output=True,cwd=r,env={**os.environ,'GIT_TERMINAL_PROMPT':'0','GCM_INTERACTIVE':'never'},timeout=30)
secret=dict(v.split('=',1) for v in credential.stdout.splitlines() if '=' in v).get('password')
if not secret:raise SystemExit('GitHub browser authentication is required. No credential files written.')
headers={'Authorization':'Bearer '+secret,'Accept':'application/vnd.github+json','User-Agent':'Aethernia-approved-R7','X-GitHub-Api-Version':'2022-11-28'}
def request(path,method='GET',data=None):
 payload=json.dumps(data,ensure_ascii=False).encode('utf-8') if data is not None else None
 req=urllib.request.Request(path if path.startswith('https:') else api+path,data=payload,method=method,headers={**headers,**({'Content-Type':'application/json'} if payload is not None else {})})
 try:
  with urllib.request.urlopen(req,timeout=90) as response:return json.load(response)
 except urllib.error.HTTPError as e:
  body=e.read(2000)
  try:message=json.loads(body).get('message','')
  except Exception:message=''
  raise RuntimeError('GitHub HTTP '+str(e.code)+' '+message) from None
name='Aethernia_Alfa_0.5.2_R7_Inventario_Windows.zip';zipfile=r/'PARA_COMPARTIR/Aethernia_Alfa_Windows.zip';expected='ea8655c707fb21e68c77255dc65d45625221bd735389092c193815749055f003';size=939889274
notes='''Versión aprobada de Crónicas de Aethernia — Alfa 0.5.2 R7 (Windows x64).

**Para jugar:** descarga el ZIP, extrae toda la carpeta y abre Aethernia.exe. No requiere Unity; conserva Aethernia_Data y las DLL junto al ejecutable. Sin partidas personales.

- Inventario ampliado de8 a64 objetos, con espacio independiente para misión.
- Ambas elecciones delconvoy pueden cobrarse con mochila llena, sin volver alreino; decisión yrecompensas se guardan una sola vez.
- Correcciones de colisiones y navegación en escenarios; conservación de campaña, personajes Tripo, audio, construcción/economía yRPG/RTS.
- Partidas anteriores compatibles conR7; las nuevas conmás de8 objetos requieren esta revisión.

Validación registrada:48comprobaciones Editor,7NUnit dirigidas,Windows55/49/guía y205comprobaciones portátiles. Build0errores/2avisos anteriores. ZIPCRC y184archivosSHA verificados. Quedan pruebas humanas/FPS/audio yrecorrido nuevo completoII–V; la incidencia histórica concompañero muerto delcapítuloIV sigue documentada.

SHA256: `ea8655c707fb21e68c77255dc65d45625221bd735389092c193815749055f003` (939889274bytes).

El repositorio incluye fuentes yrecursos propios/Tripo deproducción. Para editar el clon, consultar Docs/DEPENDENCIAS_EXTERNAS_R7.md: algunos originales AssetStore requieren adquisición/importación separada bajo su licencia. El ejecutable incluye el juego completo. Historial conservado, sin force ni eliminación deramas.
'''
if a.mode=='prepare':
 assert zipfile.is_file() and zipfile.stat().st_size==size
 with zipfile.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest()==expected
 sha=subprocess.check_output(['git','rev-parse','HEAD'],cwd=r,text=True).strip()
 branches=[request('/branches/'+b)['commit']['sha'] for b in ['main','dev']];assert branches==[sha,sha],'Publish source first'
 existing=[x for x in request('/releases?per_page=30') if x['tag_name']==tag]
 if existing:
  release=existing[0];assert release['draft'],'Release already published; verify rather than overwrite'
 else:release=request('/releases','POST',{'tag_name':tag,'target_commitish':sha,'name':'Crónicas de Aethernia — Alfa 0.5.2 R7','body':notes,'draft':True,'prerelease':False})
 state={'id':release['id'],'tag':tag,'sourceCommitPrepared':sha,'url':release['html_url'],'draft':True,'assets':[]}
 receipt.write_text(json.dumps(state,indent=2),encoding='utf-8')
 checksum=logs/'SHA256SUMS.txt';checksum.write_text(expected+'  '+name+'\n',encoding='ascii')
 for f,assetname in [(zipfile,name),(checksum,'SHA256SUMS.txt')]:
  with f.open('rb') as stream:digest=hashlib.file_digest(stream,'sha256').hexdigest()
  assets=request('/releases/'+str(release['id'])+'/assets');same=[v for v in assets if v['name']==assetname]
  if same:
   asset=same[0];assert asset['state']=='uploaded' and asset['size']==f.stat().st_size and asset.get('digest')=='sha256:'+digest,'Existing asset differs; do not overwrite'
  else:
   url=release['upload_url'].split('{')[0]+'?'+urllib.parse.urlencode({'name':assetname});total=f.stat().st_size;sent=0;last=0
   def chunks():
    global sent,last
    with f.open('rb') as stream:
     while True:
      block=stream.read(2*1024*1024)
      if not block:break
      yield block;sent+=len(block)
      if sent-last>=64*1024*1024 or sent==total:
       print(json.dumps({'upload':assetname,'sentMB':round(sent/1048576,1),'totalMB':round(total/1048576,1)}),flush=True);last=sent
   req=urllib.request.Request(url,data=chunks(),method='POST',headers={**headers,'Content-Type':'application/zip' if assetname.endswith('.zip') else 'text/plain','Content-Length':str(total)})
   with urllib.request.urlopen(req,timeout=180) as response:asset=json.load(response)
   assert asset['state']=='uploaded' and asset['size']==total and asset.get('digest')=='sha256:'+digest,'Server asset verification failed'
  state['assets'].append({'id':asset['id'],'name':assetname,'bytes':asset['size'],'digest':asset['digest'],'url':asset['browser_download_url']});receipt.write_text(json.dumps(state,indent=2),encoding='utf-8')
 print(json.dumps({'draftPrepared':True,'id':state['id'],'assets':len(state['assets'])}),flush=True)
else:
 state=json.loads(receipt.read_text(encoding='utf-8-sig'));release=request('/releases/'+str(state['id']));sha=subprocess.check_output(['git','rev-parse','HEAD'],cwd=r,text=True).strip()
 assert all(request('/branches/'+b)['commit']['sha']==sha for b in ['main','dev'])
 tagged=request('/git/ref/tags/'+tag)['object'];tagsha=request('/git/tags/'+tagged['sha'])['object']['sha'] if tagged['type']=='tag' else tagged['sha'];assert tagsha==sha
 if a.mode=='publish':
  assert release['draft'];release=request('/releases/'+str(state['id']),'PATCH',{'draft':False,'prerelease':False,'target_commitish':sha,'make_latest':'true'})
 assert not release['draft'];assets=request('/releases/'+str(state['id'])+'/assets')
 assert all(any(v['name']==x['name'] and v['state']=='uploaded' and v.get('digest')==x['digest'] and v['size']==x['bytes'] for v in assets) for x in state['assets']) and len(state['assets'])==2
 state['assets']=[{'id':v['id'],'name':v['name'],'bytes':v['size'],'digest':v['digest'],'url':v['browser_download_url']} for v in assets if v['name'] in {x['name'] for x in state['assets']}]
 state.update({'draft':False,'verified':True,'sourceCommit':sha,'main':sha,'dev':sha,'url':release['html_url'],'publishedAt':release['published_at']});receipt.write_text(json.dumps(state,indent=2),encoding='utf-8');print(json.dumps({k:state[k] for k in ['verified','sourceCommit','url','assets']},ensure_ascii=False),flush=True)
