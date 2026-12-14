import urllib.request,inspect,json
s=inspect.getsource(urllib.request.AbstractHTTPHandler.do_request_)
lines=s.splitlines();matches=[]
for i,line in enumerate(lines):
 if 'Content-type' in line or 'x-www-form-urlencoded' in line:matches.extend(lines[max(0,i-1):i+2])
print(json.dumps({'urllib_default':matches}))
