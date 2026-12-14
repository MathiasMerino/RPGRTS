from pathlib import Path
from html import escape
import json,os
r=Path.cwd()
assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
d=r/'Docs';logs=r/'ProyectoRPGRTS/Logs/MasterV8'
names=[f'{race}_{cls}' for race in ['HUMAN','ELF','DWARF','ORC'] for cls in ['Warrior','Mage','Monk']]
def pic(p,label):
 if not p.exists():return ''
 url=Path(os.path.relpath(p,d)).as_posix()
 return f'<figure><a href="{escape(url)}"><img loading="lazy" src="{escape(url)}" alt="{escape(label)}"></a><figcaption>{escape(label)}</figcaption></figure>'
parts=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia V8: revisión real de personajes</title><style>body{background:#13191c;color:#e2dbcd;font:17px system-ui;max-width:1500px;margin:32px auto;padding:16px}h1,h2{color:#d0ac6d}.row{display:flex;gap:12px;overflow:auto}figure{margin:0;flex:1;min-width:180px;max-width:370px}img{width:100%;height:340px;object-fit:contain;background:#090d0f}figcaption{padding:8px}section{border-top:1px solid #6c5c39;margin-top:32px;padding-top:14px}a{color:#d0ac6d}</style><h1>Crónicas de Aethernia · revisión V8</h1><p>Capturas auténticas de Unity y renders del original en Blender. Los dibujos de referencia NO son modelos. La revisión humana de fidelidad, manos, ropa y clipping continúa pendiente. No implica campaña o build Windows terminadas.</p>']
for n in names:
 capture='HUMAN_MageV3' if n=='HUMAN_Mage' else n
 parts.append('<section><h2>'+n.replace('_',' ')+'</h2><div class="row">')
 parts.append(pic(r/'LocalProduction/CharacterV6/References'/f'{n}_Original.png','Referencia artística 2D'))
 parts.append(pic(r/'LocalProduction/MasterV8'/n/f'{n}-front.png','Original 3D · Blender'))
 if n=='ORC_Warrior':
  for p in (r/'LocalProduction/CharacterV6').glob('**/*front.png'):
   parts.append(pic(p,'Original 3D · Blender'));break
 for pose in ['Idle','Run','Attack','Defeat','Crouch']:
  parts.append(pic(logs/f'{capture}_{pose}.png',pose+' · Unity optimizado'))
 parts.append('</div></section>')
parts.append('<section><h2>Menú y selección</h2><div class="row">')
for n in ['before-main-1366','after-main-1366','after-creation-orc-1920','after-creation-dwarf-1366']:
 parts.append(pic(logs/'UI'/f'{n}.png',n))
parts.append('</div><p>HumanMageV3: báculo corporal retirado y capa reparada con UV y pesos conservados; costura del panel pendiente de revisión artística. V1/V2 rechazados y conservados como historial. Optimización triangular con baking; no se afirma retopología quad.</p><p>Pruebas: 302 checks en doce personajes publicados; 81 de escudo; 18/18 NUnit Production2 y 9/9 inventario. No equivalen a victorias de campaña ni validación humana.</p></section></html>')
out=d/'MASTER_V8_REVIEW.html';out.write_text(''.join(parts),encoding='utf-8')
print(f'Gallery written; {sum(1 for p in parts if "<figure>" in p)} existing image blocks')
