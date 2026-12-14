"""Signed delivery helper. Never prints signed URLs or keys. Local temporary payload removed."""
import json, pathlib, sys, urllib.request
p=pathlib.Path(sys.argv[1])
try:
    cfg=json.loads(p.read_text(encoding='utf-8'))
    class NoRedirect(urllib.request.HTTPRedirectHandler):
        def redirect_request(self,*args,**kwargs): return None
    op=urllib.request.build_opener(NoRedirect)
    if cfg['operation']=='upload':
        data=pathlib.Path(cfg['source']).read_bytes()
        if len(data)!=cfg['size_bytes']: raise ValueError('Upload size changed')
        request=urllib.request.Request(cfg['url'],data=data,headers=cfg['headers'],method='PUT')
        with op.open(request,timeout=90) as r: status=r.status
        print(json.dumps({'uploaded_bytes':len(data),'http_status':status}))
    else:
        dest=pathlib.Path(cfg['destination'])
        dest.parent.mkdir(parents=True,exist_ok=True)
        if dest.exists(): raise ValueError('Refusing to overwrite existing delivery')
        sys.path.insert(0,str(pathlib.Path('LocalTools/TripoHttp').resolve()))
        import httpx
        with httpx.Client(http2=True,follow_redirects=False,timeout=120) as client:
            response=client.get(cfg['url']); response.raise_for_status(); data=response.content
        dest.write_bytes(data)
        print(json.dumps({'downloaded_bytes':len(data),'destination':str(dest)}))
finally:
    p.unlink(missing_ok=True)
