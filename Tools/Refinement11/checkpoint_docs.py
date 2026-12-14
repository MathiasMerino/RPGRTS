from pathlib import Path
import json,collections
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve()
assert Path.cwd().resolve()==root
p=root/'ProyectoRPGRTS/Logs/Refinement11'
counts={}
for key in ['front','camp','group','integration','visual','mine','shop','companions']:
 f=p/(key+'-result.json')
 if f.exists():counts[key]=json.loads(f.read_text(encoding='utf-8-sig'))['passed']
state=root/'Docs/AI_STATE.md'
s=state.read_text(encoding='utf-8-sig')
s=s.replace('Camp17+resto evidencia capturas auténticas Logs/Refinement11/after-* ybefore-*.','Capturas reales Logs/Refinement11/after-*; casa antes/después con misma cámara e iluminación.')
s=s.replace('Rescue NUnit10/10; archivo rescue-editmode.json comprobar si sobrevivió recarga.','NUnit Refinement11:18/18 aprobadas (rescate+economía), rules-tests-current.json NDJSON.')
s=s.replace('Pendiente verificar visualmente casa sustituida,layouts 720/768/1080/1440 y nacimiento de nivel.','Casa y pausa comprobadas a720/768/1080/1440; captura de nivel en próxima recompensa nativa.')
s=s.replace('Mina de oro,comerciante de equipo,botín/gestión grupo refinados AÚN PENDIENTES.','Mina:2vetas200oro,cargo físico nativo,trabajadores,reserva persistente;24checks PASS.\nElia:tienda real,equipo/suministros;botín con halo/TMP;22checks PASS (drop QA explícito).\nCompañeros:retratos,PV,roles,reserva,equipo nativo;28checks PASS;contexto Taller/Cuartel PASS.')
s=s.replace('Pendiente pruebas RTS contexto/reclutas,regresión,misiones I–V tras V11 y compilación Windows.','Campaña V11 nueva:Capítulo I Guerrero enano PASS;II–V en curso;build Windows pendiente.')
state.write_text(s,encoding='utf-8')
check=root/'CHECKLIST.md'
if 'V11-LOCAL-REFINEMENT' not in check.read_text(encoding='utf-8-sig'):
 with check.open('a',encoding='utf-8') as f:f.write('\n\n## V11-LOCAL-REFINEMENT — 2026-12-04\n| ID | Estado | Resultado / aceptación | Evidencia |\n|---|---|---|---|\n| V11-UI | En desarrollo | Menú,creación,pausa,árbol pasivo,grupo con retratos;capturas y límites documentados | Logs/Refinement11 |\n| V11-TACTICAL | En desarrollo | Mover,selección activa,derribo/auxilio;regresión continua pendiente | group-result.json;rules-tests-current.json |\n| V11-ECONOMY | Completado y verificado | Mina física,reserva finita,comercio manual,Elia,contexto Cuartel;slots QA aislados | mine/shop/integration/companions-result.json |\n| V11-HOUSE | Completado y verificado | Visual original preservado/desactivado SOLO MAIN;TimberHouse existente;física original | house-before/after.png |\n| V11-CAMPAIGN | En desarrollo | Partida nueva I–V y build propia;sin sustituir evidencia V10 | continuous-route.json |\n| V11-HUMAN | Pendiente | Arte,balance,teclado físico,otras clases/rutas y FPS interactivo | No presentar Alfa0.4 definitiva |\n')
reg=root/'REGISTRO_CAMBIOS.md'
if 'V11-LOCAL-REFINEMENT' not in reg.read_text(encoding='utf-8-sig'):
 with reg.open('a',encoding='utf-8') as f:f.write('\n\n## 2026-12-04 — V11-LOCAL-REFINEMENT (en desarrollo)\nImplementación local en MAIN:menú/pausa,preview,kit y descanso,Mover/auxilio,talentos pasivos,mercado,mina,Elia,halo de botín,compañeros y casa reutilizada. Sin Git/Tripo/compras. Respaldos con SHA fuera de Assets; originales preservados.\nPruebas dirigidas reales: '+json.dumps(counts,ensure_ascii=False)+';NUnit18/18. No sumar como regresión global. I nuevo PASS;II–V/build pendientes.\nFallos QA conservados:icono SpriteMultiple y localización de PartyWorld corregidos;Escape virtual no certificado;consulta de reclutamiento incluía otro panel oculto, filtro acotado;texto de plazas vacías recortaba, abreviado y comprobado. Selección de edificio ya no se sustituye al refrescar contador.\n')
print(json.dumps(counts))
