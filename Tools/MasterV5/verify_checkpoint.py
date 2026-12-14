from pathlib import Path
import re,json
from urllib.parse import unquote
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
page=root/'Docs/MASTER_V5_REVIEW.html'
paths=[(page.parent/unquote(x)).resolve() for x in re.findall(r'<img[^>]+src="([^"]+)"',page.read_text(encoding='utf-8'))]
missing=[str(p) for p in paths if not p.is_file()]
if missing:raise SystemExit(str(missing))
from PIL import Image
for p in paths:
 with Image.open(p) as im:
  im.verify()
s=root/'Docs/AI_STATE.md'
text=s.read_text(encoding='utf-8')
text=text.replace('Al cerrar: MAIN abierta/limpia/Edit; autoTick/backgroundfalse, verificar estado final.','Cierre verificado: MAIN abierta/limpia/Edit; autoTick/backgroundfalse; Console0errores nuevos desde327.')
s.write_text(text,encoding='utf-8')
print(json.dumps({'gallery_images_valid':len(paths),'state_lines':len(text.splitlines()),'main':'Aethernia_Chapter01_Gameplay','remaining':'Bloque C magos antiguos, D mundo/NPC, aprobación humana e input E sintético intermitente'},ensure_ascii=False))
