from pathlib import Path
from html import escape
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert r.resolve()==Path.cwd().resolve()
src='../ProyectoRPGRTS/Logs/VisibleFix26/'
items=[('Molino: geometría, cubierta PBR y camino','mill-fixed-1920.png'),('Carreta con colisión y paso lateral','cart-fixed-1920.png'),('Guardia de aldea, cámara de inspección','guard-inspection-1920.png'),('Selector completo: enano','creation-dwarf-1920.png'),('Selector completo: elfo','creation-elf-1920.png'),('Formaciones RTS en barra inferior','rts-toolbar-fixed-1920.png'),('Enano en combate RPG real','rpg-dwarf-1920.png'),('Elfo en combate RPG real','rpg-elf-1920.png')]
models=[(race+' · '+cls,race+'_'+cls+'-model.png') for race in ['elf','dwarf'] for cls in ['warrior','monk','mage']]
def cards(values):
 return '\n'.join(f'<figure><a href="{src+file}"><img loading="lazy" src="{src+file}" alt="{escape(title)}"></a><figcaption>{escape(title)}</figcaption></figure>' for title,file in values)
body='''<!doctype html><html lang="es"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Aethernia · FullPower26</title>
<style>body{background:#101616;color:#e9e0ca;font:16px/1.5 system-ui;margin:0 auto;max-width:1500px;padding:32px}h1,h2{color:#d9b873}a{color:#ebc980}section{display:grid;grid-template-columns:repeat(auto-fit,minmax(370px,1fr));gap:18px}figure{margin:0;background:#192020;border:1px solid #66563c;padding:9px;border-radius:5px}img{display:block;width:100%;height:auto}figcaption{padding:10px 5px}.models{grid-template-columns:repeat(auto-fit,minmax(300px,1fr))}.models img{width:auto;max-width:100%;margin:auto}small{color:#b4baa8}</style>
<h1>Aethernia · FullPower26</h1><p>Capturas auténticas de Unity. Las seis razas/clases son derivados locales de los humanos Tripo, con proporciones/esqueleto y geometría adicionales. Son candidatos revisables, sin aprobación artística final.</p>
<p>Las capturas RPG muestran acciones aceptadas, incluidos fallos de dado. No acreditan seis campañas completas ni la calidad final de Baldur’s Gate 3.</p><h2>Escena jugable</h2><section>'''+cards(items)+'''</section><h2>Vista real del selector de personajes</h2><section class="models">'''+cards(models)+'''</section><p><small>También se guardan variantes 1366×768 de las pantallas jugables en Logs/VisibleFix26. Los retratos del HUD siguen siendo los humanos originales. Las imágenes son renders; la aceptación estética corresponde a revisión humana.</small></p></html>'''
(r/'Docs/FULLPOWER26_CAPTURAS.html').write_text(body,encoding='utf-8')
print('Gallery:',len(items)+len(models),'referenced actual Unity renders; no image synthesis')
