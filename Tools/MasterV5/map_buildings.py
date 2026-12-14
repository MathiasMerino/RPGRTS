from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldExpansion03/RegionalMiniMap.cs';s=p.read_text(encoding='utf-8')
row='for(int i=0;i<flow.Session.State.Buildings.Count&&i<buildingDots.Length;i++){var b=flow.Session.State.Buildings[i];var image=buildingDots[i].GetComponent<UnityEngine.UI.Image>();image.sprite=ProductionUiSkin.Art("Buildings/"+b.Id);image.preserveAspect=true;image.color=image.sprite!=null?Color.white:new Color(.92f,.71f,.36f);Plot(buildingDots[i],b.Position+flow.Director.Construction.PlotOrigin,min,max);}'
assert row in s;s=s.replace(row,'PlotBuildings(min,max);')
s=s.replace('RenderTerrain(min,max,"rts");','RenderTerrain(min,max,"rts");PlotBuildings(min,max);')
s=s.replace('        void RenderTerrain(', '        void PlotBuildings(Vector2 min,Vector2 max){'+row+'}\n        void RenderTerrain(')
p.write_text(s,encoding='utf-8')
p=root/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8');a=s.index('## VisualProduction06');b=s.index('## Tripo / siguiente bloque',a)
s=s[:a]+'''## VisualProduction06 — conservado
UI unificada/inventario3ranuras/arrastre/53gráficos/talismán físico; Docs/ENTREGA_VISUAL_PRODUCTION_06.md.
304aserciones dirigidas +1NUnit Guerrero131,19s históricos; NO contarlos como validación del V5 nuevo.
Fuentes Assets/LocalOnly/Production06; originales/ZIP/.blend LocalProduction/VisualProduction06.
No girar raíz del talismán normalizado; no repetir generadores ni migraciones aplicadas.
## Master V5.0 — bloque A en ejecución (2026-11-29)
Prompt: attachments/5c20e1a8-21a9-42ce-9705-891d6d68cbe1/Pasted text.txt.
GuidedIntroduction:6pasos; cofres no progresan, madera/producción/entrega sí; construcción/acción/gestión reales.
KingdomPanel.Contextual: clic izquierdo lejano propio/E cercano; dock no modal, producción/obreros/recluta/comercio.
K: resumen560x396 sin acciones duplicadas; Centro conserva ascenso, defensa, doctrina, grupo y expedición.
HudHoverHint: tooltip único; descanso abreviado; notificación de nivel compacta. Barra5indicadores.
RegionalMiniMap280x242: terreno URP384px en caché, iconos propios, flecha; defensa usa origen propio.
CoreTacticalHud: iniciativa a izquierda evita mapa. No nuevos edificios/personajes/mecánicas ni schema.
Primeras pasadas:101checks contexto y32tutorial PASS. Revalidar cambios posteriores de feedback/mapa.
Incidencias QA retenidas: empalizada exige reino3; producción autoasigna; cierre× corregido tras overflow.
Herramientas Tools/MasterV5; evidencias Logs/MasterV5; respaldos LocalBackups/20261129T050944Z* y posteriores.
Unity abierto PID27396 en esta copia, QA propia; autoTick/backgroundtrue durante trabajo.
Antes de terminar: cerrar QA, MAIN limpia/Edit y restituir autoTick/backgroundfalse.
Tripo disponible, pero saldo/cargo no consultables; acceso visual falla “kernel assets”.
Pregunta pendiente en chat por saldo exigido en §16.0operaciones pagadas MasterV5; NO generar hasta resolver.
Presupuesto330orientativo; 3elfos NUEVOS obligatorios todavía NO producidos; anteriores conservados.
''' + s[b:]
# Remove obsolete next-step/closure from V6. Preserve its receipt as history.
s=s.replace('Siguiente: Mago modular y más equipo/drops; arquitectura/LOD/perfilado Windows y revisión humana pendientes.','Siguiente: validar mapa/defensa y regresión V5; después inventario/loot y3elfos según saldo confirmado.')
s=s.replace('Cierre: MAIN abierta limpia/Edit y seleccionada; autoTick/backgroundfalse; compilación/Console actuales0errores.','V5 pendiente de cierre: no declarar completado todo el megaprompt ni resultados históricos como nuevos.')
assert len(s.splitlines())<=62,len(s.splitlines())
p.write_text(s,encoding='utf-8')
print('Map structures available in both modes; operating checkpoint updated')
