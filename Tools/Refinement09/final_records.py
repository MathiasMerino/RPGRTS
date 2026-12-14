from pathlib import Path
import json
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
base=root/'ProyectoRPGRTS/Logs/Refinement09'
b=json.loads((base/'windows-build.json').read_text(encoding='utf-8-sig'))
sm=json.loads((base/'windows-smoke-process.json').read_text(encoding='utf-8-sig'))
assert b['result']=='Succeeded' and b['errors']==0 and sm['exitCode']==0 and 'Refinement09WindowsR2' in sm['exe']
assert Path(sm['folder'],'result.txt').read_text().startswith('PASS 193 checks')
p=root/'CHECKLIST.md';s=p.read_text(encoding='utf-8-sig')
start=s.index('## REFINEMENT09');head=s[:start];tail=s[start:]
tail=tail.replace('| R09-WIN | Pendiente | Destino separado Builds/Refinement09Windows | Conservar R3 anterior; no atribuir cambios nuevos a esa build |','| R09-WIN | Completado y verificado dirigido | Builds/Refinement09WindowsR2/Aethernia.exe; R1 y R3MasterV8 preservadas | 0errores/2avisosAudioDirector heredados,193checks nativos/exit0; no campa\u00f1a completa ni FPS |')
tail+='\n- R09-UI-FINAL: glifos del diario/t\u00edtuloII corregidos; gu\u00eda40/40 repetida. EditorMAIN limpio, Play detenido. Pendientes: humano, pliegues r\u00edgidos, m\u00e1s ubicaciones y partida continua I\u2013V.\n'
p.write_text(head+tail,encoding='utf-8')
p=root/'REGISTRO_CAMBIOS.md'
with p.open('a',encoding='utf-8') as f:f.write('\n- R09-WINDOWS: R2 compilada0errores/2avisosAudioDirector previos;193checks nativos/exit0. R1 preservada, R2 incorpora correcci\u00f3n de glifos/t\u00edtuloII. Main limpia sin Play; ENTREGA_REFINE09.md y REFINE09_REVIEW.html. Aceptaci\u00f3n art\u00edstica y campa\u00f1a continua I\u2013V pendientes.\n')
p=root/'Docs/ENTREGA_REFINE09.md'
with p.open('a',encoding='utf-8') as f:f.write('\nBuild recomendada: Builds/Refinement09WindowsR2/Aethernia.exe,1513891820bytes,0errores/2avisos AudioDirector heredados;193checks nativos PASS/exit0. R1 y MasterV8R3 conservadas. EditorMAIN limpio sin Play. No necesita descargar ZIP para probar en Unity.\n')
print('Final records verified against successful R2 build/native receipt.')
