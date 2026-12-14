# Organización conservadora del proyecto

Mantenimiento posterior a E18, no fase E19 ni cambio de mecánicas. Se conserva contenido útil, provisional, de respaldo y de validación. Los GUID de los assets movidos y la configuración gráfica local previa deben mantenerse.

Nota E19: se añade `Assets/15_Civilizations` con datos opt-in y dos prefabs derivados, más AetherniaCivilizationsDemo. El inventario y las cifras de mantenimiento siguientes conservan su fecha/base5507425; no son un inventario nuevo de E19.

## Mapa principal

| Carpeta | Función y conservación |
|---|---|
| `ProyectoRPGRTS/Assets/01_Scenes` | Escena principal, candidatas jugables y escenas de soporte. |
| `02_Prefabs`, `06_Environment` | Biblioteca reutilizable de personajes, entorno y construcción. |
| `03_Scripts/Runtime`, `Editor`, `Tests` | Lógica, autoría/mantenimiento y validación separadas. |
| `04_Sprites`, `07_Characters`, `08_UI`, `09_Feedback` | Ilustraciones/modelos/clips provisionales, UI y efectos; siguen teniendo utilidad. |
| `05_Docs` | GDD original; `PlantillaUnity/Readme.asset` conserva la referencia de plantilla. |
| `10_Demo` a `14_Progression` | Capas de configuración/recursos de etapas. E18 reutiliza dependencias anteriores: no son carpetas descartables. |
| `15_Civilizations` | Catálogo de razas/culturas E19, reglas compartidas y dos variantes de prefabs; modelos/materiales previos reutilizados. |
| `Settings` | URP y configuración; `Input/InputSystem_Actions.inputactions` agrupa el asset de entrada conservando su GUID. |
| `TextMesh Pro` | Recursos compartidos del paquete; se respeta su estructura. |
| `LocalOnly`, `07_Characters/MonkMeshy` | Experimentos privados; se mantienen excluidos de Git y de la entrega pública. |
| `Docs` | Guías y diseño aplicables; [índice](README.md). |
| `Docs/Historial` | Etapas, validaciones antiguas, seguimientos y contexto completo conservado. |
| `Docs/Validacion`, `Images`, `Videos` | Evidencia seleccionada, no cachés; se conserva en Git. |
| `Documentacion` | Dirección artística, conceptos y referencias de origen; no mover por parecido con arte importado. |
| `Tools` | Herramientas de validación, empaquetado, arte y mantenimiento. [Índice](../Tools/README.md). |

## Escenas locales

- Principal jugable en `Assets/01_Scenes/00_MAIN/AetherniaProduction2.unity`. Menú **Tools → Aethernia → Open Main Scene** o búsqueda `l:MAIN_SCENE` en Project. Abre la escena y pulsa **Play → Nueva partida**.
- `Assets/01_Scenes/01_GAMEPLAY` contiene 16 escenas secundarias para juego, comparaciones y regresión. AetherniaAlphaCandidate, AetherniaArtEnv01, AetherniaCivilizationsDemo, AetherniaCoreRefine01, AetherniaE20Warfare, AetherniaE21Campaign, AetherniaE22LivingWorld, AetherniaE23IntegratedAlpha, AetherniaExpeditions, AetherniaFirstDemo, AetherniaProgressionDemo, AetherniaUx01Demo, AetherniaUx02World, AetherniaVillageDemo, AetherniaVisualPolish, PlayablePrototype.
- `Assets/01_Scenes/02_SUPPORT` contiene `SampleScene` (pruebas de referencias y Play), `TechnicalSandbox` (base del prototipo y pruebas) y `AetherniaArtEnv01Study` (autoría ambiental). `Assets/LocalOnly/E17/MeshyReview.unity` sigue en el estudio privado.
- No se verificaron escenas sin uso que se pudieran archivar. Los 20 archivos reubicados y sus GUID se cotejaron con `LocalBackups/20261112T031538Z-manual-0ba304`.
- Perfil activo **Aethernia Windows** en `Assets/Settings/Build Profiles`. Production 2.0 tiene índice 0, seguido de PlayablePrototype. SampleScene queda deshabilitada en la lista global y se abre desde las pruebas de Editor.
- Unity 36/36. Incluye apertura desde el menú, perfil Windows, referencias, tres héroes, Ruinas, música y conquista RTS. Recibo en `ProyectoRPGRTS/Logs/LocalTools/20261112T032103Z-ea6730-results.xml`.

## Unity: qué sigue siendo útil

El inventario [RECURSOS_UNITY.csv](Validacion/Organizacion/RECURSOS_UNITY.csv) distingue dependencias actuales E18, código/herramientas, escenas de regresión, fuente de diseño y recursos históricos/provisionales reutilizables. No estar en el grafo de una escena no demuestra que un asset sea inútil: puede ser una carga dinámica, candidato de importación, alternativa o recurso de pruebas.

No se renombran las carpetas por etapa porque los generadores y validadores existentes utilizan rutas conocidas. Se evita duplicar modelos, materiales o texturas. Los dos movimientos internos son:

- `Assets/Readme.asset` → `Assets/05_Docs/PlantillaUnity/Readme.asset`.
- `Assets/InputSystem_Actions.inputactions` → `Assets/Settings/Input/InputSystem_Actions.inputactions`.

Se ejecutan con `AssetDatabase.MoveAsset`, manteniendo GUID y `.meta`. Las escenas y el GDD no se guardan ni regeneran. Método de mantenimiento: `Aethernia/Proyecto/Organizar archivos sueltos y auditar`; no es necesario ejecutarlo para jugar.

## Compilaciones locales

`ProyectoRPGRTS/Builds/CivilizationsE19Windows` contiene la candidata E19 en validación. `Builds/ProgressionE18Windows` y el ZIP E18 se conservan como entrega anterior. Todos los ZIP históricos y las builds finales permanecen en sus rutas previas. Solo las versiones intermedias E17-r1/r2 y cinco extracciones de verificación anteriores se archivan bajo `Builds/Archivo/Intermedias` y `Builds/Archivo/Verificaciones`.

[ENTREGAS_LOCALES.json](Validacion/Organizacion/ENTREGAS_LOCALES.json) contiene el mapa de rutas y huellas de contenido antes/después. Los informes antiguos conservan sus rutas de ejecución como evidencia histórica; utilizar este mapa para localizar las copias archivadas. No se elimina contenido ni se promete ahorro de disco al archivar.

`Tools/Organize-LocalDeliveries.ps1` permite revisar el plan; `-Apply` ejecuta el archivo con comprobación SHA y destinos dentro del proyecto. Requiere PowerShell7. No es un limpiador de cachés ni elimina builds.

## Archivos regenerables y validación

`Library`, `Temp`, `Logs`, `obj`, `UserSettings`, soluciones y proyectos C# generados siguen fuera de Git. No se editan ni se purgan durante esta organización. Las capturas/vídeos originales de QA en Logs se mantienen; la evidencia seleccionada ya está en Docs.

Evidencia del mantenimiento en [Validacion/Organizacion](Validacion/Organizacion). El cambio gráfico local en QualitySettings.asset existía antes de esta tarea y se conserva; no forma parte del commit de organización. La incidencia RTS y la evaluación humana de E18 permanecen pendientes.

## Resultado de esta organización

-27documentos movidos a Historial y referencias actualizadas; las evidencias originales JSON/XML permanecen en su ubicación.
-7carpetas locales archivadas,2185archivos/1.443.566.719bytes conservados con huellas idénticas;19ZIP intactos. No se elimina contenido ni se reduce ese volumen por moverlo.
-781assets públicos inventariados:538dependencias actuales E18,129de código/herramientas fuera de ese grafo,8escenas de regresión,1fuente de diseño y105recursos reutilizables/provisionales/históricos. Los7registros privados se omiten del catálogo público.
-578GUIDde dependencias antes/después idénticos,2assets y sus.meta con bytes idénticos; cargaE18 sin scripts perdidos.
-3/3pruebas dirigidas UnityPASS: escena/física/sin privados, RPGreal+movimiento+guardar/continuar por tresclases y técnicas en controladoresRPG/RTS por tresclases. No es una nueva batería general.
-9escenas, GDD, originales privados y cambio gráfico previo conservados.

Archivo de instrucciones raíz resumido; el contexto completo anterior está en Historial. .rgignore aparta historial/medios/evidencias de búsquedas generales; abrirlos por ruta o usar rg --no-ignore cuando sean necesarios. No se han ocultado de Git ni retirado de la entrega.


## UX-01
- Escena adicional: Assets/01_Scenes/01_GAMEPLAY/AetherniaUx01Demo.unity. Datos/mallas de autoría en Assets/16_UX01; catálogo, modelos y materiales de E19/E07/E17 compartidos.
- Informe/guía: Docs/ENTREGA_UX01.md y GUIA_UX01.md. Evidencia: Docs/Validacion/UX01, Images/UX01 y Videos/UX01.
- Build: Builds/Ux01Windows; ZIP Aethernia-UX01-Experiencia-Windows.zip, independiente de las veinte entregas anteriores. No regenerar escenas previas.

## UX-02 — ampliación autorizada de la candidata

Assets/17_UX02 conserva reglas/contenido optativos, tres cintas de camino continuas, dos fondos localmente ajustados y navegación propia; AetherniaUx02World es la escena para revisar. Se reutilizan los mismos interiores/prefabs/materiales/modelos/clips de UX01/E19. No se eliminan las escenas candidatas ni las bibliotecas anteriores. Build en Builds/Ux02Windows; guía GUIA_UX02.md e informe ENTREGA_UX02.md. Evidencias públicas en Docs/Images/UX02, Videos/UX02 y Validacion/UX02; logs/intermedios nativos en ProyectoRPGRTS/Logs/Ux02QA, ignorados. Meshy/LocalOnly y QualitySettings ajenos se conservan. No repetir WorldExplorationBuilder.Create sobre la escena existente; Refine es autoría dirigida, no arranque.
