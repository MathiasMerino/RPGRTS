from pathlib import Path
import json
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert r.resolve()==Path.cwd().resolve()
p=r/'CHECKLIST.md'
s=p.read_text(encoding='utf-8-sig')
if 'FP26-CART' not in s:
 s+='''
## FULL POWER26 — bugs visibles y variantes raciales (2026-11-26)
| ID | Estado | Aceptación, archivos y pruebas |
|---|---|---|
| FP26-CART | Completado y verificado | Chapter01Author/main: collider/obstacle activos y navegación lateral; Chapter01Flow.wagonApproach corrige marcador interior. Movimiento directo/clic/interacción PASS; CapítuloI4/4. |
| FP26-MILL | Completado y verificado | VisibleFix26/FrontierWindmill, MillApproach y Nav privados: torre/puerta medidas, cubierta con normales y PBR, acceso misión. Nav/URP/rutas reales PASS; captura final pendiente tras build. Aprobación artística separada. |
| FP26-NPC | Completado y verificado | Main: tres guardias usan human_guard derivado; reclutador VillagerMan; originales desactivados/conservados, funciones intactas. Avatar/Play/misiones PASS. |
| FP26-RTS | Completado y verificado | CampaignFormationView/DemoRtsOverlay/RtsDeployment/RtsBattleController: barra inferior, selección/órdenes y mensajes específicos. Preparación/llegada, libre/bloqueado atómico, no solapamiento1920/1366 PASS. |
| FP26-RACE | Completado y verificado | DerivedRaces26: seis FBX/prefabs de razas×clases más guardia Blender; catálogo/factory/presenter/support/preview/RaceVisualVariant. Seis selecciones/Walk/llegada/save-load y ataques reales PASS;105muestras de deformación. Calidad final pendiente humana; no generaciones Tripo. |
| FP26-REG | Completado y verificado | NUnit nuevas: CapítuloI4/4, construcción1/1 y tácticas3/3. JSON en Logs/VisibleFix26. Primer lote1/4 falla en objetivo dentro del carro; corrección seguida de4/4. No regresión global nueva. |
| FP26-WIN | En desarrollo | Build.Run usa perfil existente con main+territorio y carpeta nueva Builds/Aethernia_FullPower26. Publicar estado real al terminar compilación y QA aislada; no sobrescribir previos. |
| FP26-HUM | Pendiente | Aprobación visual/usabilidad, retratos raciales, animaciones diferenciadas por clase, largas sesiones, perfilado final y salto de calidad BG3. Studio no controlable;0créditos usados. |
'''
 p.write_text(s,encoding='utf-8')
p=r/'REGISTRO_CAMBIOS.md'
s=p.read_text(encoding='utf-8-sig')
if 'FULL POWER26 — COLISIONES' not in s:
 s+='''
### 2026-11-26 · FULL POWER26 — COLISIONES, MOLINO, RTS Y RAZAS
Carreta antes sin collider/obstacle por autoría: ambos activos y generador corregido sin reejecutarlo. La regresión encontró marcador de misión dentro del carro: Chapter01Flow referencia ahora un acceso lateral serializado, sin cambiar objetivos/recompensas. Primer lote CapítuloI1/4; repetición4/4 tras corrección. Movimiento directo/clic, interacción y exclusiónNav comprobados.
Molino Tripo incorrecto conservado/desactivado. Prefab nuevo con torre3.4m, puerta1.05×2m, cubierta/velas, suelo de aproximación y Nav propios; recolocado para no solaparse visualmente con la casa. Caras invertidas de cubierta corregidas; material PBR de arcilla reutilizado sin modificarlo.
RTS: barra de formación inferior con skin común, estados/botones anteriores conservados; foco inicial del héroe y mensajes de despliegue específicos. Libre/bloqueado atómico, órdenes/llegada y layout1920/1366 PASS.
Siete derivados Blender locales sobre humanos Tripo: elfo/enano×Guerrero/Monje/Mago y guardia aldeano. Cambian proporciones/malla y reposo del esqueleto coherentemente, añaden orejas/barbas/casco/coleto/broquel, comparten PBR/UV/pesos/perfil y sockets. Catálogo privado26 solo MAIN, factory y preview consultan raza/clase con fallback previo. Tres guardias y reclutador sustituyen visuales antiguos desactivados; IDs/reglas/colisiones originales conservados.
Piloto élfico deformado y orientaciones incorrectas detectados en capturas y corregidos; orejas/barbas revisadas. Seis selecciones, desplazamiento, persistencia y ataques reales en MAIN PASS;105muestras de malla animada sin NaN/explosiones. Nuevas NUnit8/8: CapítuloI4, construcción1 y tácticas3, sin general nueva. Tácticas incluye escena heredada; los bloques Play raciales sí usan MAIN.
Blender portable4.5.17 oficial verificado SHA; Store5.3 deniega ejecución directa. No instalación global/plugins, Git, publicaciones ni consumoTripo. CUA no disponible por módulo ausente; saldoStudio del usuario no verificado. Privados/originales/ZIP y escenas anteriores conservados; respaldos puntuales con .meta. Build nueva en curso, QA Windows aún no declarada aprobada.
'''
 p.write_text(s,encoding='utf-8')
p=r/'Tools/VisibleFix26/README.md'
s=p.read_text(encoding='utf-8').replace('MillApproach: pendiente hasta acabar la regresión que ocupa el Editor.','MillApproach/RoofMaterial: autorías ya aplicadas; camino y cubierta PBR propia. No repetir.')
p.write_text(s,encoding='utf-8')
print('Checklist/change log checkpoint updated; Windows and human approval remain open')
