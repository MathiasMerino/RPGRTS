from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==r
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8')
s=s.replace('# AI_STATE — V11.2 EN DESARROLLO; entrega anterior Windows 0.4.2','# AI_STATE — V11.2 R2 EN DESARROLLO; candidata Windows0.4.3')
s=s.replace('NUnit R112Echo lanzado4:22UTC enmodo sync quedó esperando;NO declarar PASS.','NUnit3/3PASS; bloqueoera diálogo deescena sucia enbatch. Cancelado, backup/reabierta MAIN limpia.')
s=s.replace('No enviar comandos mutantes mientrasese run ocupaPipeline;timeout600s≈4:32UTC.','R2compatibilidad: panelantiguo conserva acción depreparar; fixtureclonada5checksPASS, sin modificarassets.')
s=s.replace('Builds/AetherniaAlpha042Windows/Aethernia.exe y ZIP0.4.2 intactos; no nuevo build aún.','Builds/AetherniaAlpha043R2Windows/Aethernia.exe:0errores/2avisos heredados AudioDirector. R1/0.4.2conservados.')
s=s.replace('Liberar runner tras timeout; activarautoTick yusarNUnit async conlímite acotado.','R2Windows:39pista/30UI/30nav+62checksdriver(3clases nuevasLv2);legacy193PASS. Recibos windows-r2-*.json.')
s=s.replace('Terminar WallsQA: comprobarcasillas renderizadas trasactualizaciónHUD, no solo mover.','Cuadrícula final visible PASS. Editorcontinuación realEnanoIII:campamento31checks+convoy30checks, premio/decisión/reload.')
s=s.replace('Tools/Refinement112/prepare_validation.py prepara suitecompartida Editor/Windows fuera deAssets.','FreshChapter nativo estáejecutándose enEditor:WarriorHuman nuevo, entrenamiento/producción/RTS; adaptador fueraNUnit.')
s=s.replace('Staging/Refinement112Checks.cs aún NO instalado; añadir driver explícito para build0.4.3.','Suitecompartida enRuntime/Diagnostics/Refinement112Checks.cs yRefinement112PlayerSmoke.cs; soloQA explícita.')
s=s.replace('Corregir aviso claro debolsa llena alrecibirmensajeIII;capturasfinales deicono/preview.','Avisobolsa llenaIII integrado; icono/preview finalcapturados1920/1366. R1ZIPcrc/SHA/x64/extracción/portable193PASS.')
s=s.replace('Validar partida nueva/actual enWindows, buildx64separada, ZIP/CRC/SHA yoriginalesSHA.','Pendienteahora:terminar FreshChapter;package_release_r2.py corre;portableR2Legacy, SHAoriginales, FinishEditor ydocs finales.')
p.write_text(s,encoding='utf-8');print('AI_STATE actualizado,',len(s.splitlines()),'líneas; no repetir checkpoint.py antiguo.')
