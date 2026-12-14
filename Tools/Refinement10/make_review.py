from pathlib import Path
import html
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
def pic(name,label,width=''):
 p=root/'ProyectoRPGRTS/Logs/Refinement10'/name
 if not p.exists():return ''
 url='../'+p.relative_to(root).as_posix()
 return '<figure><a href="'+url+'"><img loading="lazy" src="'+url+'"></a><figcaption>'+html.escape(label)+'</figcaption></figure>'
s=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia — Corrección 10</title><style>body{background:#151b20;color:#dfd9ca;font:17px system-ui;margin:28px}h1,h2{color:#cbb27b}.row{display:flex;gap:12px;flex-wrap:wrap}figure{margin:0 0 18px;width:48%}img{width:100%;background:#080c0e}figcaption{padding:8px}.catalog figure{width:31%}a{color:#cbb27b}</style><h1>Aethernia — Corrección de previews y continuidad</h1><p>Capturas reales de Unity. El cuerpo ajeno procedía de la vista previa oculta del inventario, no del prefab racial. Corrección local sin Tripo ni regeneraciones.</p>']
for race,cls in [('dwarf','monk'),('elf','warrior')]:
 s+=['<h2>'+race+' / '+cls+'</h2><div class="row">',pic('before-'+race+'-'+cls+'.png','Antes: superposición reproducida'),pic('after-'+race+'-'+cls+'-1920.png','Después: modelo racial original limpio'),pic('orbit-'+race+'-'+cls+'-1920.png','Giro mediante handler real de UI'),pic('inventory-after-'+race+'-'+cls+'.png','Inventario del personaje con equipo actual'),'</div>']
s+=['<h2>Control de las12combinaciones</h2><div class="row catalog">']
for race in ['human','elf','dwarf','orc']:
 for cls in ['warrior','mage','monk']:s.append(pic('after-'+race+'-'+cls+'-1920.png',race+' / '+cls))
s+=['</div><h2>Campaña desde una partida real del capítulo I</h2><div class="row">']
for stage in ['expedition-reward','chapter2-defense','chapter2-complete','chapter3-first-mission']:s.append(pic('campaign-'+stage+'.png',stage))
s+=['</div><p>Ruta propia: descanso pagado, Ilan, expedición, defensa RTS, pista, recompensa II y primera misión III. Warps de QA para el alcance físico de NPC; no recorrido humano ni partida nueva I–V completa. Pruebas IV/V separadas y reglas de guía se detallan en los recibos de Logs/Refinement10.</p><p>Escena: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.</p></html>']
(root/'Docs/REFINE10_REVIEW.html').write_text(''.join(s),encoding='utf-8')
print('Review HTML created with authentic existing captures.')
