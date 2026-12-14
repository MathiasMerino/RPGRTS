"""Local MCP transport, no agent/model turn. Credentials remain inside Codex OAuth."""
import json,pathlib,subprocess,shutil,threading,queue,time,sys,urllib.request,urllib.parse,hashlib
ROOT=pathlib.Path(r"C:\Users\Mathy\Desktop\PROYECTO GAME")
OUT=ROOT/"LocalProduction/RacialV3/Private"
if pathlib.Path.cwd().resolve()!=ROOT:raise RuntimeError("Wrong workspace")
OUT.mkdir(parents=True,exist_ok=True)
p=subprocess.Popen([shutil.which("codex.cmd"),"app-server","--stdio","-c","mcp_servers.node_repl.enabled=false"],stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=subprocess.DEVNULL,text=True,encoding="utf-8",bufsize=1)
q=queue.Queue()
def reader():
 for line in p.stdout:
  try:q.put(json.loads(line))
  except ValueError:pass
threading.Thread(target=reader,daemon=True).start()
n=0
def rpc(method,params,timeout=90):
 global n
 n+=1;p.stdin.write(json.dumps({"jsonrpc":"2.0","id":n,"method":method,"params":params})+"\n");p.stdin.flush()
 end=time.monotonic()+timeout
 while time.monotonic()<end:
  try:r=q.get(timeout=1)
  except queue.Empty:continue
  if r.get("id")==n:
   if "error" in r:raise RuntimeError(str(r["error"].get("code"))+": "+r["error"].get("message","RPC failure"))
   return r.get("result")
  if "id" in r and "method" in r:
   p.stdin.write(json.dumps({"jsonrpc":"2.0","id":r["id"],"error":{"code":-32601,"message":"No interactive requests in local production transport"}})+"\n");p.stdin.flush()
 raise TimeoutError("Unknown acceptance; recover original idempotency identity: "+method)
def unpack(r):
 if r.get("isError"):raise RuntimeError(json.dumps(redact(r)))
 value=r.get("structuredContent")
 if value is None:value=json.loads("\n".join(c["text"] for c in r.get("content",[]) if c.get("type")=="text"))
 return value
def redact(v):
 if isinstance(v,dict):return {k:("[private URL omitted]" if "url" in k.lower() else "[private headers omitted]" if k in ["required_headers","Authorization","Cookie"] else redact(x)) for k,x in v.items()}
 if isinstance(v,list):return [redact(x) for x in v]
 return v
def save(tag,value): (OUT/(tag+".json")).write_text(json.dumps(value,indent=2),encoding="utf-8")
class NoRedirect(urllib.request.HTTPRedirectHandler):
 def redirect_request(self,*args):raise RuntimeError("Transfer redirect refused")
def transfer(url,data=None,headers=None):
 if urllib.parse.urlsplit(url).scheme!="https":raise RuntimeError("HTTPS required")
 req=urllib.request.Request(url,data=data,headers=headers or {},method="PUT" if data is not None else "GET")
 with urllib.request.build_opener(NoRedirect).open(req,timeout=100) as resp:return resp.read()
try:
 rpc("initialize",{"clientInfo":{"name":"aethernia_racial_v3","version":"1.0.0"},"capabilities":{"experimentalApi":True}})
 p.stdin.write('{"jsonrpc":"2.0","method":"initialized"}\n');p.stdin.flush()
 tid=rpc("thread/start",{"cwd":str(ROOT),"ephemeral":True})["thread"]["id"]
 def call(tool,args):return unpack(rpc("mcpServer/tool/call",{"server":"tripo","threadId":tid,"tool":tool,"arguments":args}))
 mode=sys.argv[1]
 if mode=="upload":
  file=pathlib.Path(sys.argv[2]).resolve();tag=sys.argv[3];data=file.read_bytes()
  if (OUT/(tag+".json")).exists():raise RuntimeError("Existing upload record; reuse its object_key")
  grant=call("tripo_create_image_upload_grant",{"content_type":"image/png","size_bytes":len(data)})["upload_grant"]
  save(tag+"-grant",{"object_key":grant["object_key"],"file":str(file.relative_to(ROOT)),"upload_confirmed":False})
  transfer(grant["upload_url"],data,grant["required_headers"])
  result={"object_key":grant["object_key"],"file":str(file.relative_to(ROOT)),"bytes":len(data),"sha256":hashlib.sha256(data).hexdigest()};save(tag,result);print(json.dumps({"uploaded":True,"tag":tag,"bytes":len(data)}))
 elif mode=="call":
  tool=sys.argv[2];args=json.loads(pathlib.Path(sys.argv[3]).read_text(encoding="utf-8-sig"));tag=sys.argv[4]
  inventory=json.loads((OUT/"tools.json").read_text())["data"][0]["tools"];schema=inventory[tool]["inputSchema"]
  for k in schema.get("required",[]):
   if k not in args:raise RuntimeError("Missing "+k)
  if any(k not in schema.get("properties",{}) for k in args):raise RuntimeError("Unexpected argument")
  if "idempotency_key" in args and (OUT/(tag+"-intent.json")).exists():raise RuntimeError("Existing intent; recover, never blindly resubmit")
  if "idempotency_key" in args:save(tag+"-intent",{"tool":tool,"arguments":args,"submitted_utc":time.strftime("%Y-%m-%dT%H:%M:%SZ",time.gmtime())})
  result=call(tool,args);save(tag,redact(result));print(json.dumps(redact(result)))
 elif mode=="export-download":
  export_id=sys.argv[2];dest=pathlib.Path(sys.argv[3]).resolve();tag=sys.argv[4]
  if dest.exists():raise RuntimeError("Export already downloaded")
  result=call("tripo_get_model_export",{"export_id":export_id});save(tag,redact(result))
  def find_urls(v):
   if isinstance(v,dict):return [x for k,x in v.items() if k=="download_url" and x]+[u for k,x in v.items() if k!="download_url" for u in find_urls(x)]
   if isinstance(v,list):return [u for x in v for u in find_urls(x)]
   return []
  urls=find_urls(result)
  if len(urls)!=1:raise RuntimeError("Export metadata did not return exactly one download URL; stop this export")
  response=subprocess.run([shutil.which("node.exe"),str(ROOT/"Tools/RacialV3/fetch_h2.cjs")],input=json.dumps({"url":urls[0]}).encode(),capture_output=True,timeout=100)
  if response.returncode:raise RuntimeError(response.stderr.decode(errors="replace"))
  blob=response.stdout;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(blob);print(json.dumps({"exportDownloaded":str(dest.relative_to(ROOT)),"bytes":len(blob),"sha256":hashlib.sha256(blob).hexdigest(),"magic":blob[:12].decode("ascii",errors="replace")}))
 elif mode in ("download","preview"):
  model_id=sys.argv[2];dest=pathlib.Path(sys.argv[3]).resolve();tag=sys.argv[4]
  if dest.exists():raise RuntimeError("Download already exists; inspect instead of overwriting")
  result=call("tripo_get_model_asset",{"model_id":model_id});save(tag,redact(result));response=subprocess.run([shutil.which("node.exe"),str(ROOT/"Tools/RacialV3/fetch_h2.cjs")],input=json.dumps({"url":result["model"]["image_url" if mode=="preview" else "model_url"]}).encode(),capture_output=True,timeout=100);
  if response.returncode:raise RuntimeError(response.stderr.decode(errors="replace"))
  blob=response.stdout;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(blob)
  print(json.dumps({"downloaded":str(dest.relative_to(ROOT)),"bytes":len(blob),"sha256":hashlib.sha256(blob).hexdigest(),"magic":blob[:4].decode("ascii",errors="replace")}))
 else:raise RuntimeError("Unsupported mode")
except Exception as e:
 print(json.dumps({"failed":True,"message":str(e)}));sys.exit(1)
finally:
 p.stdin.close()
 try:p.wait(timeout=5)
 except subprocess.TimeoutExpired:p.terminate()
