from pathlib import Path
import json,hashlib
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
logs=root/'ProyectoRPGRTS/Logs/Refinement111';docs=root/'Docs'
phase=json.loads((logs/'phase0-result.json').read_text(encoding='utf-8-sig'));fresh=json.loads((logs/'continuous-route.json').read_text(encoding='utf-8-sig'));inputs=json.loads((logs/'protected-inputs.json').read_text())
assert phase['success'] and fresh['success']
for key,item in inputs['inputs'].items():assert hashlib.sha256(Path(item['immutableBackup']).read_bytes()).hexdigest()==item['sha256']
report='''# V11.1 — diagnóstico dirigido, 2026-12-04
La última ejecución humana sí corresponde a Builds/AetherniaAlpha04Windows: Player.log identifica esa carpeta.
No se atribuye el problema a una build antigua. Application.version era0.1.0 en todas las builds; falta identificación fiable de versiones.
La escena MAIN contiene WorldV10,CampRestSystem,MineWorksites yEquipmentMerchant activos.

La partida elegida por el usuario es Guerrero elfo4,XP60,6edificios eIlan: respaldochapter01-frontier-v1.json.backup-20261204-144704394.
El archivo activo es otro Guerrero humano2,creado después;ambos originales y15archivos protegidos conSHA antes de cualquier prueba.
Prueba B:copia REAL del elfo4:carga nativa conserva identidad,XP,salud,recursos,equipo,edificios,compañero y77hechos narrativos.
Migración V11 agrega únicamente kit1 y2hechos técnicos. Ficha/árbol abren desde interfaz real. Recarga conserva kit sin duplicar.
La copia del humano2 también conserva sus datos. Evidencia56comprobaciones combinadas:Logs/Refinement111/phase0-result.json.
Prueba A:partida NUEVA termina CapI por ruta nativa;sin recursos/hechos/victorias fabricados. WarpsQA de interacción documentados.
Esto es una línea base de compatibilidad/acceso,NO validación total de V11.1.

| Función | Diagnóstico comprobado | Acción |
|---|---|---|
| Cargar partida | Su botón llama a Continue igual que Continuar:no hay selector de archivos ni acceso a respaldos | Implementar selector y copias de trabajo seguras |
| Menú/creación/pausa V11 | Conectados aMAIN ypresentes en buildV11;acabado aún rechazado por usuario | Rediseñar y probar presentación |
| Campamento | Kit migra correctamente en partida elegida;acceso mediante inventario,poco evidente | Mejorar acceso contextual y probar acciones reales |
| Árbol |9rangos pasivos conectados,no árbol profundo de técnicas activas | Integrar habilidades con comportamiento ycompatibilidad |
| Mina/mercado/Elia | Implementación V11 contextual;no se demuestra aquí cada acción sobre partida real | Pruebas B específicas pendientes |
| Subida de nivel | Cartel V11 no cumple dirección artística;reemplazo nuevo en pruebas | Medallón,recompensas,animación ycallbacks nativos |
| Guardado antiguo | La copia elegida es compatible;no se observó pérdida/reset enbaseline | Mantener originales ycomprobar resto del gameplay |

Los resultados V11 de193Windows eI–V son históricos de esa versión;no validan código nuevoV11.1.
'''
(docs/'DIAGNOSTICO_V111.md').write_text(report,encoding='utf-8')
state='''# AI_STATE — Aethernia V11.1 local
2026-12-04. SOLO C:/Users/Mathy/Desktop/PROYECTO GAME;sinGit/subagentes.
Unity6000.5.8f1 URP17.5.0;Pipeline7800 PID51724,batch;otras copias NO tocar.
## Encargo vigente
V11.1 adjunto46d42c85;retoma V11 íntegro. No cerrar como alfa final por pruebas aisladas.
MAIN Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity.
OriginalesV10/V11/builds/ZIP/Production2/personajes/cripta preservados.
## Fase0 comprobada
Último Player.log humano apunta aBuilds/AetherniaAlpha04Windows:eraV11,no buildantigua.
Application.version0.1.0 no distingue versiones;identificador pendiente.
BUG REAL:Cargar partida llama al mismoContinue;no selector ni acceso a respaldos.
Usuarioelige ElfoGuerreroNv4 XP60,6edificios eIlan como saveavanzado de referencia.
Original:chapter01-frontier-v1.json.backup-20261204-144704394.
Activo:HumanoGuerreroNv2;ambos protegidos,15archivosSHA en LocalBackups/V111-user-saves-*.
Logs/Refinement111/protected-inputs.json identifica copias ySHA;NO cargar originals como slots QA.
PruebaB:elfo4REAL conservaNombre,raza,nivel,XP,salud,recursos,equipo,edificios,Ilan,77hechos.
PruebaB:humano2REAL también conserva datos. Baselinecombinada56checks PASS.
Kit1 migra una vez,2hechos técnicosv11;árbol visible desdeficha;guardado/recarga sin duplicar.
PruebaA:partida NUEVA CapI completo PASS,ruta nativa,warpsQA;sinfabricarrecursos/hechos/victorias.
Docs/DIAGNOSTICO_V111.md distingueausente/inaccesible/contextual/compatibilidad.
## Implementación actual
V11 preservado:menú,preview12,pausa,camp-kit,descanso4/2,Mover/Auxiliar,mina,mercado,Elia,botín,grupo,casa.
KingdomManagementWorld conserva evento ycola nativos de nivel.
NUEVO LevelCelebrationView:medallón,clase,recompensas,tintaporclase,animación,modal/continuar/árbol.
FantasyOrnamentGraphic:geometría original UI;activaruseLegacyMeshGeneration=false es imprescindible.
Fallovisualinicial:marcos invisibles por ruta MeshLegacy,numeroTMP recortado;corregidos,enrevalidación.
Capturasdefectuosas retenidas Logs/Refinement111/levels/render-defect.
Chapter01Tests.Route actualizado para abrir árbol/cerrar celebración mediantebotones reales.
LevelQA:3partidas nuevas,misión llegadaXP12/Nv2,punto gastado,save/load sin repetircelebración.
NO darporválido el render hasta inspeccionar capturas corregidas ymesh/número visibles.
## Pruebas ylímites
V11histórico:I–VGuerreroEnano,18reglas,193Windows+193ZIP;NO esregresiónV11.1.
V11.1actual:phase0-result.json ycontinuous-route.json;nuevalínea base A/B.
LevelQA usa XP nativo;no fixtureNivelDirecto. Aún no buildV11.1.
Originales se verificanporSHA al cierre. No Git/compras/Tripo en esta fase.
## Continuar
1Validar capturasnivel3clases corregidas;conservar fallos yresponder solo resultados reales.
2SelectorCargar conpersonaje/nivel/respaldo;copias de trabajo/multislot sin sobrescribir originales.
3Árbolcon técnicas activas nativas ypasivos,compatibilidad avances anteriores;UIactorIlan.
4Pulido menú/creación/pausa,acceso campamento/base/economía ypruebasfuncionales A/B.
5CampañaI–V/RTS/regresión,buildWindowsV11.1 separada,20capturas ymatrizdeverificación.
No repetir autores Setup/House/MineSetup/WorldV10 ni parcheadores V11 sobre assets guardados.
No ejecutar Tools/Refinement11/final_docs.py:pisaría esta memoria conestadoantiguo.
EditorautoTick/background habilitados duranteQA;restaurar alfinal sin cerrarimportaciones.
'''
(docs/'AI_STATE.md').write_text(state,encoding='utf-8')
for name in ['CHECKLIST.md','REGISTRO_CAMBIOS.md']:
 p=root/name
 if 'V111-PHASE0-USER-SAVE' not in p.read_text(encoding='utf-8-sig'):
  with p.open('a',encoding='utf-8') as f:f.write('\n\n## V111-PHASE0-USER-SAVE — 2026-12-04\n15archivos originales respaldadosSHA;copiarealElfoGuerrero4 elegida por usuario yHumano2 conservan datos;baseline56PASS;partida nueva CapI nativoPASS.Cargar=Continuar era bug de acceso real,sin selector.BUILDV11confirmada porPlayer.log,no atribuira ejecutableantiguo.Diagnóstico Docs/DIAGNOSTICO_V111.md.Nuevacelebración3clases porXPnativo en pruebas;fallovisual deMeshLegacy/TMP retenido/corregido,renderpendienteverificación.No buildV11.1 todavía.\n')
print('Checkpoint V11.1: phase0 evidence recorded, originals protected; no whole-phase completion claimed.')
