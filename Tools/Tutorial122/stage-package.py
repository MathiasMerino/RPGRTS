from pathlib import Path
p=Path('Tools/Tutorial122/package_release.py');s=Path('Tools/Tutorial121/package_release.py').read_text(encoding='utf-8-sig').replace('Tutorial121','Tutorial122').replace('windows-build-r2.json','windows-build.json').replace('windows-r2-process.json','windows-raw-process.json').replace('0.5.1','0.5.2').replace('Tutorial_Contextual','Capitulo_Guiado')
a=s.index("readme='''");z=s.index("'''",a+10)
s=s[:a]+'''readme=\x27\x27\x27CRÓNICAS DE AETHERNIA — ALFA 0.5.2 / V12.2
Abre Aethernia.exe junto a Aethernia_Data y las DLL incluidas. Para compartir, envía esta carpeta completa o su ZIP.
Controles: WASD / clic derecho para caminar; E interactuar; I inventario; M mapa; B construir; K reino; ESC cerrar o pausa.
Capítulo I: Mara y la carga → territorio → Centro → Granja → Taller → Vivienda si falta población → Mina en un yacimiento → Cuartel → Tarek → dos soldados → defensa RTS → molino.
La producción es automática con trabajadores, insumos, reservas finitas y espacio. Selecciona físicamente cada productor para asignar habitantes.
B: categoría y plano reales; vista verde/roja; clic izquierdo confirma; ESC cancela sin coste. Se reutilizan los edificios existentes.
El sendero y la flecha dorada siguen el objetivo; Mostrar/Ocultar camino y Ayuda permiten ajustarlos aunque la tarjeta esté desactivada.
RPG: Mover muestra casillas de1m. Dorado libre, rojo ocupado, gris fuera de alcance. Clic derecho mueve; destinos rechazados no gastan movimiento.
Tras el molino, habla con Tarek para Ilan. En tu territorio: Compañeros → incorporar. Centro → Preparar expedición → confirmar2alimentos. Abrir/cancelar no cobra y no se repite el cargo.
ESC cierra primero el diálogo/submenú abierto; desde exploración abre pausa. Guardar ofrece nueva ranura o sobrescritura con respaldo. Cargar abre una copia del archivo seleccionado.
El convoy presenta dos decisiones exclusivas. ESC permite posponer; elección, recompensa, fragmento y siguiente objetivo se guardan.
Tus partidas originales no se incluyen en esta carpeta. La build0.5.1 y versiones anteriores se conservan por separado.
Validación: recorrido nativo del CapítuloI/RTS, UI con entrada de teclado/ratón, compañeros/suministros, convoy en copias de prueba,48trayectos de4razas y producción física.
Límites: candidata para revisión humana de legibilidad, audio, comodidad y balance. Sin certificación FPS ni recorrido nuevo completo deII–V. Continúa pendiente la incidencia histórica de la patrullaIV cuando muere el acompañante.
\x27\x27\x27'''+s[z+3:]
p.write_text(s,encoding='utf-8')
