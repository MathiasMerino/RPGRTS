from pathlib import Path
import json
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement111'
build=json.loads((logs/'windows-build.json').read_text(encoding='utf-8-sig')) if (logs/'windows-build.json').exists() else None
state='''# AI_STATE — Aethernia V11.1 local
2026-12-04. SOLO C:/Users/Mathy/Desktop/PROYECTO GAME; sin Git/subagentes.
Unity6000.5.8f1 URP17.5.0; Pipeline7800 PID51724 batch. No tocar otros proyectos.
## Encargo
V11.1 adjunto46d42c85 continúa V11; ninguna fase completa por pruebas aisladas.
MAIN: Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
Production2/escenas/modelos/cripta/buildsV10/V11 preservados.
## Partidas originales protegidas
Usuario eligió Elfo Guerrero4 XP60 Mathias;6edificios,Ilan0PV,77hechos,0puntos.
Activo original distinto: HumanoGuerrero2; el Player.log real prueba que usaba buildV11.
15originales SHA en LocalBackups/V111-user-saves-20261204-145633.
Logs/Refinement111/protected-inputs.json identifica fuentes y SHA; nunca escribir fuentes.
56checks baseline A/B preservan personajes,XP,recursos,equipo,edificios,compañeros.
Pruebas usan SOLO copias Logs/Refinement111; advanced-gameplay.json conserva recuperación/trade reales.
## Implementado y comprobado en Editor
Cargar era alias Continue: ahora archivo de aventuras con retrato,raza,clase,nivel yrespaldos.
Load genera copia nueva byteidéntica; nuevas aventuras no pisan otras; última selección persistente.
slots-result.json29PASS; pointer traversal/corruptos rechazados. No se cambió pointer real de usuario.
LevelCelebrationView reemplaza cartel: retrato,medallón,recompensas,emblema,animación,Continuar/árbol.
3clases ganaronXP12/Nv2 por misión nativa; puntos gastados/save/load sin replay;1920/1366 inspeccionados.
Fallo inicialMeshLegacy/marcos/número corregido; capturasdefectuosas conservadas levels/render-defect.
Árbol: técnicas activas nativas +pasivos;1punto,coste/nivel/clase,efectos existentes.
Migración conserva técnicas antiguas sin regalar puntos;elfo4 mantiene Guardia/Grito.
classes-result.json:3CapI nuevos completos,Guerrero4/Mago3/Monje4 y técnicas aprendidas con puntos reales.
Mago3 conserva Runa; Explosión exige4 y aún no se probó adquisición en esa ruta.
Ilan0 antiguo sin muerte explícita migra como estabilizado; descanso pagado lo recupera y aparece una vez.
advanced-gameplay-result.json40PASS: casa,descanso2comida,mercado manual,costes,árbol,cuartel acceso,reload.
companion-combat-result.json43PASS: muerte explícita no revive,actorIlan/Guardia/foco,Mover,Auxiliar.
HP0 rescate y muerte permanente son fixtures aislados; resto usa copia real; warpsQA declarados.
Menú lateral animado sobre aldea3D;12previews con escenario piedra reutilizado;pausa/config versión0.4.1.
front-result.json37PASS; capturas1366/1920 inspeccionadas. No nuevos Tripo ni cambios personajes.
## Campaña y validación
continuous-final.json: ruta nueva GuerreroHumano I–V,misiones,costes,producción,RPG/RTS,resolución yreload.
Adaptadores pausaron en celebraciones: reanudados sin repetir/fabricar progreso, fallos retenidos en backups.
Arc45 terminó nativamente pero LogAssert sin scope falló fueraNUnit: NO reportar NUnit1/1PASS.
Logs/MasterV8/arc45-20261204-165608 conserva combate/victoria; guardado final continuous-final-save.json.
Inputs QA históricos prestados ylatest restaurados byteporbyte; borrowed-input-restored.txt.
Console desdecursor744:sin errores nuevos;groundTruth0. WarningsAudioDirector antiguos separados.
## Siguiente
QA Windows dedicado argumento-aetherniaV111Smoke preparado; no se instala/ejecuta en partida normal.
Build separada Alpha041Windows, sin reemplazar Alpha04; validar pruebas nuevas+193heredadas yZIP.
Completar matriz A/B/Windows ycapturas;no afirmar certificación humana,teclado físico niFPS.
Faltan B completos mina/reclutamiento/RTS/Elia/equipo;acceso cuartel no demuestra reclutamiento.
Dos monedas/árbolprofundo/artefinal no completados; documentar límites en matriz, no inventar aprobación.
No repetir autores/generadores ni Tools/Refinement11/final_docs.py ni checkpoint.py antiguo.
EditorautoTick/background true duranteQA; restaurar al terminar sin cerrar Editor.
'''
state+=('Build actual: '+str(build['result'])+' '+str(build['output'])+'; standalone pendiente por consultar recibos.\n') if build else 'BuildV11.1 aún pendiente; V11Windows/193+193 son históricos, no validan cambios nuevos.\n'
(root/'Docs/AI_STATE.md').write_text(state,encoding='utf-8')
for filename,text in [('CHECKLIST.md','\n### V111-INTEGRATION — En desarrollo, verificación parcial\n- Archivo real de partidas y copias seguras; celebración nueva 3clases con XP nativo; árbol activo; recuperación compatible de Ilan y controles correctos de compañero.\n- Evidencias: Logs/Refinement111/{slots,level,classes,advanced-gameplay,companion-combat,front}-result.json.\n- I–V GuerreroHumano completado; adaptador LogAssert sinscope registrado, no NUnitPASS. BuildWindows ymatriz en curso.\n'),('REGISTRO_CAMBIOS.md','\n### 2026-12-04 — V111-INTEGRATION\nSelector de aventuras seguro, LevelCelebrationView/FantasyOrnamentGraphic, progresión activa compatible, CampRestSystem recupera Ilan antiguo sin borrar muerte permanente, CampaignSkillsView respeta actor. Menú/preview medieval y versión0.4.1. Pruebas y límites en Docs/AI_STATE.md y Logs/Refinement111. Originales protegidos; sin Git/Tripo/compras.\n')]:
    p=root/filename;s=p.read_text(encoding='utf-8-sig')
    if '### V111-INTEGRATION' not in s and '### 2026-12-04 — V111-INTEGRATION' not in s:p.write_text(s+text,encoding='utf-8')
print('Checkpoint local actualizado; memoria '+str(len(state.splitlines()))+' líneas.')
