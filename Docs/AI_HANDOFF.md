# AI_HANDOFF — Claude → Codex

2026-11-11. Sin Git. Unity estaba abierto (lock activo, 23:21): no ejecuté Unity ni modifiqué nada bajo `Assets`.

## Tipografía de UI — diagnóstico

**Causa identificada.** El font asset no es el problema: `Assets/10_Demo/Fonts/AetherniaBodySDF.asset` es Liberation Sans dinámica, SDFAA, muestreo 90, padding 9, atlas 2048, bilineal. Cubre ñ, acentos y ¿¡ desde el TTF. Los 61 `Text` heredados de la escena tienen su `LegacySdfPresenter` (61/61), así que todo el HUD se dibuja con TMP. Las causas respaldadas por código son otras:

1. **`DemoFrontEnd.cs:68` — `canvas.pixelPerfect=true` con `ScreenMatchMode.Expand`** (hipótesis principal). A 1366×768 la escala es 1,067: el ajuste a píxel desplaza cada glifo de forma desigual → bordes irregulares y espaciado tembloroso. La escena también serializa un `m_PixelPerfect: 1`.
   - Corrección: `pixelPerfect=false` en ambos.
2. **`CombatFeedbackPresenter.cs:124–125` — números de daño con `TextMesh` heredado** (comprobado). Fuente bitmap a 48 px escalada en mundo, sin SDF: dientes de sierra seguros.
   - Corrección: `TextMeshPro` 3D con el mismo font asset (`fontSize≈4.8`, alineación centrada); cambiar el campo `Font font` por `TMP_FontAsset`.
3. **Atlas dinámico que se reescribe en cada sesión** (el asset cambió a las 23:16). No pixela, pero ensucia el archivo.
   - Corrección: atlas estático con ASCII + Latin-1 + `“”…—·×` y fallback dinámico a `LiberationSans SDF`.

**Archivos existentes modificados por mí:** ninguno. Todo lo nuevo vive en `Assets/24_Typography` (carpeta propia, asmdef de Editor aislado). Originales también en `LocalBackups/FontsOFL-20261111`.

**Preparado (Unity libre, 66 s, sin errores):**
- `Fonts/`: Cinzel Regular/Bold y Source Sans 3 Regular/Semibold/Italic, con sus licencias OFL 1.1 (repos oficiales NDISCOVER/Cinzel y adobe-fonts/source-sans).
- `SDF/`: cinco font assets estáticos — `Aethernia Body`, `Body Strong`, `Body Italic` (SDFAA con hinting, 72/8, 2048×1024) y `Aethernia Heading`, `Title` (SDFAA, 96/12, 2048²). 209 glifos: ASCII, Latin-1 y `–—“”…•·×€`. Fallback a `AetherniaBodySDF` y `LiberationSans SDF` (Cinzel no trae flechas).
- Presets de material: `Titulo Oro`, `Subtitulo`, `Dialogo`, `HUD`, `Boton`, `Aviso`, `Dano`.
- Generador: `Editor/AetherniaTypographyBuilder.Build` (no regenera lo existente).

**Prueba efectuada.** Hoja de muestra 1:1 en `Builds/Production2/Captures/Typography_Specimen_{768,1080}.png`: los seis font assets, incluido el antiguo, salen suaves de 13 a 36 px con ñ y acentos. Confirma que el pixelado no viene del font asset. No es una comparación de pantallas del juego.

**Integración para Codex (archivos compartidos, no tocados):**
- Jerarquía: títulos → `Title` + `Titulo Oro`; subtítulos → `Heading` + `Subtitulo`; diálogos y misiones → `Body` + `Dialogo`; HUD, inventario, estadísticas → `Body` + `HUD`; botones → `Body Strong` + `Boton`; avisos → `Body Strong` + `Aviso`; daño → `Body Strong` + `Dano`.
- Punto único: `DemoFrontEnd.Font` y el tema de `VerticalSliceHud` (`theme.Font`) → `Aethernia Body SDF`. `DemoWidgets.Text` puede elegir `Title` cuando `size ≥ 30`.
- Aplicar (1) y (2) de arriba. Cinzel es solo versalitas: no usarla por debajo de 17 px.
- Coste: unos 16 MB de atlas en memoria; bajar `Heading`/`Title` a 1024² si importa.

**Validación pendiente.** Game View a 1920×1080 y 1366×768, antes y después: menú, selección, diálogo, HUD RPG/RTS, inventario, avisos. Nitidez, recortes y solapes a 13–15 px. Los dientes de sierra no están declarados corregidos.

## Hallazgos anteriores aún abiertos
- `CharacterCombatAnimationPresenter.LateUpdate`: `SetCombat` queda tras el retorno por `ExternallyControlled`.
- Un solo perfil de animación (`WarriorHumanoid.asset`) para las tres clases.
- `EditorBuildSettings` no incluye la escena principal.
- Música `Streaming` + carga en segundo plano: pasar a `CompressedInMemory`.
