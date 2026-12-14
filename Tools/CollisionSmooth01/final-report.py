from pathlib import Path
import json,hashlib,datetime
root=Path('.')
p=root/'ProyectoRPGRTS/Logs/CollisionSmooth01'
manifest=json.loads((p/'protected-inputs.json').read_text(encoding='utf-8-sig'))
saves=json.loads(Path(manifest['manifest']).read_text(encoding='utf-8-sig'))
bad=[x['source'] for x in saves if not Path(x['source']).exists() or hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()!=x['sha256']]
result={'success':not bad,'protectedSaves':len(saves),'mismatches':bad}
(p/'saves-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
assert not bad,bad
report='''# Colisiones y movimiento — 2026-12-12
Copia local: Desktop/PROYECTO GAME. Solo Unity; sin Git ni cambios de modelos o mecánicas.
## Corrección comprobada
- Dos sólidos de pruebas/escala invisibles bloqueaban al héroe: reproducido con movimiento real y NavMesh.Raycast.
- Nueve sólidos obsoletos desactivados: bloque de navegación, cubo de escala, dos postes y cinco troncos sin visual correspondiente.
- Cuatro marcadores antiguos pasan a triggers; conservan interacciones, sin detener el cuerpo. Tres obstáculos de navegación asociados desactivados.
- Casas, mostrador, muros, troncos visibles, suelos, puertas y sus reglas permanecen sólidos.
- Navegación recalculada exclusivamente para MAIN en Chapter01CollisionSmooth.asset; VillageComposed.asset compartido no se modifica.
- DemoHeroMotor permite deslizarse tangencialmente ante paredes, con tres barridos acotados, radio/altura del agente y control de pendientes. Continúa limitado por NavMesh y colisiones físicas.
## Archivos de producto
Assets/03_Scripts/Runtime/Demo/DemoHeroMotor.cs
Assets/01_Scenes/01_GAMEPLAY/Aethernia_Chapter01_Gameplay.unity
Assets/Art/Environments/Aethernia/VisibleFix26/Navigation/Chapter01CollisionSmooth.asset (+meta)
## Verificación ejecutada
- Compilación: cero errores, dos avisos CS0618 heredados de AudioDirector.
- QA: 117 comprobaciones / 32 recorridos reales: humano, elfo, enano, orco; aldea, bosque, campamento, cripta. Movimiento directo, caminos, suelo, pared y parada de animación.
- Deslizamiento junto a casa: avance tangencial comprobado; presión continua no atraviesa el muro.
- CoreQA reutilizada: 55 comprobaciones de teclado/ratón, ESC, guardado/carga y cuadrícula RPG; 108 líneas visibles. No demuestra victoria ni campaña completa.
- RTS: orden nativa de formación en preparación; héroe y dos reclutas avanzan y llegan sobre NavMesh. No es una batalla completa.
- Las 21 partidas/selector protegidos conservan SHA256. Respaldos puntuales fuera de Assets.
- Recibos: ProyectoRPGRTS/Logs/CollisionSmooth01/{scene-fix,qa-result,core-result,rts-result,saves-verification}.json.
## Límites y fallos conservados
Pruebas exploratorias preservadas: primer destino tras cubo incluía un NPC real; mostrador exige rodeo; primer ensayo de deslizamiento ejecutaba la DLL anterior antes del refresco explícito. Corregida la preparación QA, sin quitar sólidos legítimos.
No se ha validado cada polígono ni una campaña completa II–V; revisión humana pendiente. Incidencia de Ilan heredada continúa abierta.
La build Windows R4 anterior se conserva y no incorpora esta corrección local; no se ha pedido generar otra build.
No repetir SceneFix.cs: es una autoría puntual protegida por existencia del nuevo NavMesh. QA y herramientas fuera de Assets.
'''
Path('Docs/COLISIONES_MOVIMIENTO_01.md').write_text(report,encoding='utf-8')
print('Saved scoped report; protected saves',len(saves),'PASS')
