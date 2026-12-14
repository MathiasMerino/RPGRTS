from pathlib import Path
import re,json
from PIL import Image
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
p=root/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8').replace('Cierre en verificación: MAIN/Edit; devolver autoTick/backgroundfalse. Ver entrega y galería VisualProduction06.','Cierre: MAIN abierta limpia/Edit y seleccionada; autoTick/backgroundfalse; compilación/Console actuales0errores.')
assert len(s.splitlines())<=60
p.write_text(s,encoding='utf-8')
p=root/'Docs/ENTREGA_VISUAL_PRODUCTION_06.md';s=p.read_text(encoding='utf-8')
s+='\nCierre: MAIN limpia y seleccionada en Editor, autoTick/background desactivados. Compilación y Console actuales sin errores; Pipeline conserva el CS1503 corregido como entrada histórica. No se borró Console. GUID principal idéntico al respaldo y0.meta faltantes en recursos nuevos.\n'
p.write_text(s,encoding='utf-8')
gallery=root/'Docs/VISUAL_PRODUCTION_06_REVIEW.html'
pictures=re.findall(r'<img src="([^"]+)"',gallery.read_text(encoding='utf-8'))
for relative in pictures:
 path=(gallery.parent/relative).resolve()
 assert path.is_file(),path
 with Image.open(path) as im:
  assert im.width>=1280 and im.height>=720
print(json.dumps({'gallery_images_verified':len(pictures),'state_lines':len((root/'Docs/AI_STATE.md').read_text(encoding='utf-8').splitlines()),'editor_receipt':'Logs/VisualProduction06/editor-final.json'}))
