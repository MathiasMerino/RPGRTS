# Tripo · inventario de entorno local

A01 Casa 1 está instalada en Production 2.0. El FBX, cuatro mapas originales y ZIP se conservan en `MODELOS_TRIPO_ORIGINALES/CASA 1`; el material de Unity usa color, normal y una textura combinada de metálico/suavidad.

| Grupo | Modelos pendientes |
|---|---|
| Arquitectura | A02 posada, A03 herrería, A04 torre de vigilancia, A05 cuartel |
| Naturaleza | **N01 roble**, N02 pino, N03 árbol seco, N04 roca |
| Objetos | **P01 pozo**, P02 carreta, P03 estatua/monumento, P04 ruinas, P05 farol/accesorios |

Próximos modelos del piloto: N01 y P01. Enviar FBX original, color base y normal; añadir máscara metálico/suavidad si existe, altura y huella en metros. Un LOD con menos triángulos y la misma silueta es opcional. Si el original es GLB, conservarlo y entregar también el FBX exportado; este proyecto no instala un importador nuevo.

En Unity: **Tools → Aethernia → Preparar entorno Tripo**. Copiar el FBX con su ID y asignar los mapas a un material URP reutilizable. El color es sRGB y la máscara lineal usa metálico en rojo y suavidad en alfa. Conservar todos los originales fuera de `Assets`; importar los mapas en la carpeta privada del ID.

Comprobar el pivote en el suelo y la escala de 1 unidad por metro. Usar huella de edificio o tronco con colisión solo donde bloquee el paso; seleccionar Solo visual para adornos. Aceptar un LOD únicamente si hay una malla más ligera válida. El prefab generado queda en `Assets/LocalOnly/TripoEnvironment/<ID>`.

A01 usa `Assets/LocalOnly/TripoEnvironment/A01/A01_House_Human_Tripo.prefab`. Malla importada de 20.088 triángulos, 28.293 vértices, una ranura, UV, normales y tangentes. Sus medidas exteriores son 4,83 × 5,00 × 5,19 m (ancho × alto × fondo), incluida la base de piedra. Giro de 180° para orientar la entrada hacia el sendero al sur. La malla ganó un 11 % de altura sobre la escala uniforme de prueba y mantuvo su huella. La toma junto al Guerrero de 1,80 m muestra una puerta baja del modelo (estimación visual de 1,4–1,5 m) y dos peldaños. La entrada sigue siendo decorativa. El prefab incluye una caja de 4,50 × 2,65 × 4,50 m y un obstáculo de navegación. Su instancia usa la caja y el obstáculo que ya existían en la parcela.

La casa está al suroeste de la plaza, junto a la cerca corta, en X −15 / Z −7. El piloto tiene un parche local de tierra y hierba con relieve, piedras del sendero, flores y matas, con materiales compartidos. Las ventanas conservan el brillo pintado del mapa original. Se reutilizan la cámara y la luz de la aldea. El recorte contextual oculta la malla completa si tapa al héroe, ya que el tejado y los muros comparten un único renderer.

Para ampliar el piloto al recibir N01 y P01: respaldar la escena y su `.meta`, respetar la senda y el paso a la puerta, comprobar ruta, cámara, sombras y colisiones, y capturar antes/después con el mismo Guerrero, encuadre y zoom.
