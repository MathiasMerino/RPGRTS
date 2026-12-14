from pathlib import Path
import json,hashlib,shutil
r=Path.cwd();q=r/'ProyectoRPGRTS/Logs/Tutorial122';load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
final=load(q/'final-result.json');assert final['success'];p2=Path(load(q/'windows-r2-process.json')['qa'])/'Logs/Tutorial122';p3=Path(load(q/'windows-r4-process.json')['qa'])/'Logs/Tutorial122';out=r/'Docs/Validacion/V122R4/Capturas';out.mkdir(parents=True,exist_ok=True);index=[]
for folder,name in [(p3,'crypt-grid.png'),(p3,'crypt-grid-1366.png'),(p3,'guidance-card-hidden.png'),(p3,'chapter-preparation-before-confirm.png'),(p2,'chapter-construction-farm.png'),(p2,'chapter-selected-building-4.png'),(p2,'chapter-selected-building-5.png'),(p2,'chapter-worker-highlight.png'),(p2,'chapter-rts-prepared.png'),(p2,'chapter-completed-1366.png'),(p2,'chapter-convoy-aid-1366.png'),(p2,'chapter-after-ration.png')]:
 source=folder/name;assert source.exists(),source;target=out/name;sha=hashlib.sha256(source.read_bytes()).hexdigest()
 if target.exists():assert hashlib.sha256(target.read_bytes()).hexdigest()==sha
 else:shutil.copy2(source,target)
 index.append({'file':target.relative_to(r).as_posix(),'source':str(source),'build':'0.5.2R4' if folder==p3 else '0.5.2R2','sha256':sha,'authentic':'Native standalone Unity camera capture, no image editing'})
(r/'Docs/Validacion/V122R4/capturas.json').write_text(json.dumps(index,indent=2,ensure_ascii=False),encoding='utf-8')
text=f'''# Aethernia V12.2 — Alfa 0.5.2 R4
Candidata técnica local del 11 de diciembre de 2026. Sin Git, compras, Tripo ni sustitución de modelos o escenas.

Abrir Unity: `Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity`, o Tools > Aethernia > Open Main Scene; pulsar Play.
Windows: `PARA_COMPARTIR/Aethernia_0.5.2_R4_Windows/Aethernia.exe`. Compartir la carpeta completa o el ZIP de la misma versión.

- Capítulo I: narrativa/carga/territorio → Centro → Granja → Taller → Vivienda si falta población → Mina en yacimiento → Cuartel → Tarek → reclutar → defensa RTS → molino → Ilan → Compañeros → Centro/expedición.
- Guía basada en objetivos, controles y costes reales. Flecha y sendero sobreviven a ocultar la tarjeta y cargar; Mostrar/Ocultar camino los controla. Las partidas con campamento terminado conservan sus requisitos anteriores.
- Compañeros avanza al abrir el panel real. Ilan activo se reconoce sin duplicarlo; puede reservarse/reincorporarse desde el campamento. Preparación regresa del submenú y cobra2alimentos solo una vez al confirmar.
- Mover muestra casillas de1m: dorado libre, rojo ocupado y gris fuera de alcance. Clic derecho mueve; destino ocupado o inválido no consume movimiento. Se corrigió el ocultamiento de LineRenderer; se conservaron las colisiones legítimas.
- ESC cierra diálogo/submenú antes de pausa. Guardar ofrece ranuras y respaldo al sobrescribir; Cargar trabaja sobre una copia. Menú principal y Continuar comprobados con entrada de teclado/ratón.
- Convoy: dos cartas, cancelar/reabrir y elegir una vez; recursos, reputación, fragmento y siguiente objetivo persistentes. Madera y alimento respetan capacidad.

## Pruebas y límites
NUnit25/25 dirigidas. Editor: Core55, CapítuloI184, preparación49, convoy49, economía34 y48recorridos reales de4razas; son comprobaciones/transiciones, no ese número de campañas.
Windows R2 completo: {final['windowsR2Full']};48trayectos y guía tras carga. R4: {final['windowsR4Focused']}, más sendero/guía y regresión portátil `{final['portable']}`. R4 cambió la orientación de Compañeros, la proyección de flecha en cámaras de captura y los helpers de prueba respecto a R2; no se repitió todo el recorrido sin cambios.
R1 falló una aserción que comparaba comida entre dos clics mientras la Granja entregaba recursos. Fallo y guardados conservados; la prueba exige ahora descuento/cola exactos inmediatamente en cada clic. No se detuvo la producción ni se redujeron las aserciones.
Build:0errores,2avisos heredados de AudioDirector. {final['privateSavesUnchanged']}archivos de guardado/selector originales intactos;70fuentes y .meta congelados. Versiones previas conservadas.
Pendientes: revisión humana de legibilidad/audio/comodidad/balance, FPS y recorrido nuevo completoII–V. Se conserva la incidencia histórica de patrullaIV cuando muere el acompañante; no se resucitó ni se declara corregida.

## Revisión humana breve
1. Nueva partida: seguir indicaciones, construir/seleccionar/asignar habitantes y dirigir dos soldados.
2. Tras molino/Tarek: abrir Compañeros, revisar Ilan, seleccionar Centro y probar cancelar/confirmar suministros.
3. Cripta: Mover, destino libre/ocupado/fuera de alcance; comprobar puertas, arcos y columnas.
4. ESC: inventario/diálogo/opciones/pausa, nueva ranura/sobrescritura, carga y Menú principal → Continuar.
5. Convoy: posponer, reabrir y elegir; volver a cargar sin duplicar recompensa.

Capturas auténticas: [índice con SHA](Validacion/V122R4/capturas.json), [cuadrícula768p](Validacion/V122R4/Capturas/crypt-grid-1366.png), [convoy768p](Validacion/V122R4/Capturas/chapter-convoy-aid-1366.png), [sendero sin tarjeta](Validacion/V122R4/Capturas/guidance-card-hidden.png).
ZIP: `{Path(final['zip']).name}`, {final['zipBytes']}bytes; SHA256 `{final['zipSHA256']}`. CRC/x64/todos los archivos extraídos verificados.
'''
(r/'Docs/ENTREGA_V122.md').write_text(text,encoding='utf-8');print('Report and authentic standalone captures:',len(index))
