from pathlib import Path
import html,json
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
out=root/'Docs/REFINE09_REVIEW.html'
def fig(rel,title):
 p=root/rel
 if not p.exists():return ''
 return '<figure><a href="../'+html.escape(rel,quote=True)+'"><img loading="lazy" src="../'+html.escape(rel,quote=True)+'"></a><figcaption>'+html.escape(title)+'</figcaption></figure>'
parts=['<!doctype html><html lang="es"><meta charset="utf-8"><title>Aethernia — Refinamiento 09</title><style>body{background:#161b20;color:#ddd7ca;font:17px system-ui;margin:36px}h1,h2{color:#ccb27b}.row{display:flex;gap:14px;flex-wrap:wrap}figure{margin:0;width:23%;min-width:230px}img{width:100%;max-height:470px;object-fit:contain;background:#101519}figcaption{padding:10px}a{color:#ccb27b}.wide figure{width:47%}</style><h1>Aethernia — Refinamiento 09</h1><p>Capturas y renders auténticos. Las comparaciones del original en Blender y la versión optimizada en Unity usan sus respectivas luces; no son pruebas fotométricas equivalentes. Revisión humana pendiente.</p>']
for name in ['ELF_Warrior','ELF_Mage','ELF_Monk']:
 ref='ELF_Mage_Body_NoStaff.png' if name=='ELF_Mage' else name+'_Original.png'
 parts+=['<h2>'+name+'</h2><div class="row">',fig('LocalProduction/CharacterV6/References/'+ref,'Referencia artística correcta'),fig('LocalProduction/Refinement09/'+name+'/'+name+'-front.png','Original HD en Blender'),fig('ProyectoRPGRTS/Logs/MasterV8/'+name+'_Idle.png','Versión anterior en Unity, conservada'),fig('ProyectoRPGRTS/Logs/Refinement09/'+name+'_Idle.png','Nueva versión optimizada/Humanoid en Unity'),'</div><div class="row">']
 for pose in ['Run','Attack','Crouch','Defeat']:parts.append(fig('ProyectoRPGRTS/Logs/Refinement09/'+name+'_'+pose+'.png',pose+' — muestra real de animación'))
 parts.append('</div>')
parts+=['<h2>Visibilidad contextual — cámara fija</h2><div class="row wide">',fig('ProyectoRPGRTS/Logs/Refinement09/rpg-occlusion-before.png','Antes: vegetación tapa actores'),fig('ProyectoRPGRTS/Logs/Refinement09/rpg-occlusion-after.png','Después: retirada local reversible, mismas colisiones'),'</div><h2>Inventario y recursos</h2><div class="row wide">',fig('ProyectoRPGRTS/Logs/MasterV8/UI/inventory-eight-1366.png','Inventario anterior'),fig('ProyectoRPGRTS/Logs/Refinement09/UI/inventory-eight-1366.png','Inventario refinado con figura3D y recursos enmarcados'),'</div><h2>Guía después del capítulo I</h2><div class="row wide">',fig('ProyectoRPGRTS/Logs/Refinement09/guide-chapter2.png','Diario: siguiente paso del capítulo II'),fig('ProyectoRPGRTS/Logs/Refinement09/guide-chapter4.png','Capítulo IV desde guardado real de III'),'</div><p>Pruebas: Logs/Refinement09. Main: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity. No se ha validado una partida nueva continua I–V ni balance de las12combinaciones.</p></html>']
out.write_text(''.join(parts),encoding='utf-8');print('Created',out.relative_to(root))
