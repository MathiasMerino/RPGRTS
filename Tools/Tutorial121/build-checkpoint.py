from pathlib import Path
import json,hashlib
r=Path.cwd();q=r/'ProyectoRPGRTS/Logs/Tutorial121'
files=['Presentation/CharacterVisualModel.cs','Demo/GuidedIntroduction.cs','Tutorial12/TutorialLessons.cs','Tutorial12/AdventurerGuideView.cs','Tutorial12/CombatDiceView.cs','Tutorial12/DestinationTrail.cs','Combat/TurnEncounter.cs','Combat/TurnEncounter.Grid.cs','Combat/TurnEncounter.Movement.cs','Combat/TurnEncounter.Group.cs','Combat/TurnEncounter.Rescue.cs','UI/CoreTacticalHud.cs','Demo/DemoSettlementPanel.Catalog.cs','World/PrototypeDirector.cs','CampaignMasterV8/MasterV8PlayerSmoke.cs','Diagnostics/Tutorial12NativeChecks.cs','Diagnostics/Tutorial12PlayerSmoke.cs']
paths=[r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'/p for p in files]+[r/'ProyectoRPGRTS/Assets/03_Scripts/Tests/Editor/Tutorial121Tests.cs']
rows=[{'path':str(p.relative_to(r)), 'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'meta':p.with_suffix(p.suffix+'.meta').exists()} for p in paths]
(q/'source-manifest.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');print(json.dumps({'sources':len(rows),'allMetaPresent':all(x['meta'] for x in rows)}))
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8-sig');a=s.index('## Checkpoint V12.1');s=s[:a]+'''## Checkpoint V12.1 — 2026-12-11
Fuente 7eb4bd12. Tutorial contextual:37IDs(34automáticos), estados yprerrequisitos; no cuota de3m.
Sanar secompleta por consumo/ganancia real; movimiento por evento nativo, sinumbral arbitrario0.5m.
Armas/escudos sinagarre validado ocultos visualmente; inventario/daño/modelos originales conservados.
Sendero independiente con toggle; D20 lateral; bordes finos/flecha alcontrol real, sin botón falso.
NUnit21/21(10nuevas+4compatibilidad+7economía); Editorentrada130 yCapítuloI161 completos.
Dadoletal17/Sequence12 presentado enExploration;12identidades184 y migración/economía34 PASS.
UI final1080/768 verificada; primeras superposiciones/fallos deQA conservados enLogs/Tutorial121.
18partidas/selector SHA intactos; manifiesto indicado enLogs/Tutorial121/protected-inputs.json.
Build0.5.1 enprogreso:Builds/AetherniaAlpha051Windows; Windows/ZIP/portátil aún pendientes.
Continuar desde recibos Logs/Tutorial121; no repetir producción ni usar0.5.0 como prueba de0.5.1.
''';p.write_text(s,encoding='utf-8')
with (r/'CHECKLIST.md').open('a',encoding='utf-8') as f:f.write('\n- [x] V12.1 técnicoEditor:21NUnit, entrada130, CapítuloI161, dadoletal17,12identidades184, economía34, bordes/UI1080/768 y18partidasSHA. Recibos Logs/Tutorial121; son comprobaciones/transiciones, no escenarios independientes.\n- [ ] V12.1 build0.5.1/Windows/ZIP/portátil/revisiónhumana en curso. No usar evidencias0.5.0 como nuevas.\n')
