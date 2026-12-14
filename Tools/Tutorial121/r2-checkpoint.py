from pathlib import Path
import json,hashlib
r=Path.cwd();q=r/'ProyectoRPGRTS/Logs/Tutorial121';p=q/'source-manifest.json'
rows=json.loads(p.read_text());(q/'source-manifest-r1.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
for row in rows:row['sha256']=hashlib.sha256((r/row['path']).read_bytes()).hexdigest()
(q/'source-manifest-r2.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8-sig').replace('2026-12-10. Solo','2026-12-11. Solo').replace('Build0.5.1 enprogreso:Builds/AetherniaAlpha051Windows; Windows/ZIP/portátil aún pendientes.','Build0.5.1R1/WindowsPASS:126entrada/159CapítuloI/34economía/184identidades; carpetaAlpha051Windows.\nR2:captionConsumir corregido;D20sepausa/ocultaenmodalesyreanudamisma cara18/Sequence9,EditorPASS.\nAdaptadorQA reintenta acercarse enotroturno siconsumiómovimiento;noampliaralcance. BuildR2/ZIP/portátilpendientes.')
p.write_text(s,encoding='utf-8')
with (r/'Docs/REGISTRO_V112.md').open('a',encoding='utf-8') as f:f.write('\n## V12.1 R1/R2 — 2026-12-11\nR1build0.5.1:0errores/2avisosAudioDirector,Windows126/159/34/184 PASS. R2 corrige rótulos secundarios y contador automático; pausa/oculta solo presentación delD20 bajo modales, reanuda el mismo18/Sequence9 sin volveratirar. Editor modalPASS. FalloQA conservado al quedarse1.80187mdeobjetivo conalcance1.8 y0.03mdemovimiento: reglas correctas;adaptador gastaotroturnoyseacerca,noaumentaalcance. BuildR2/paquete pendientes.\n')
