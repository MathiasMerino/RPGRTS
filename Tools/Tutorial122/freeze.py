from pathlib import Path
import json,hashlib
r=Path.cwd();b=r/'ProyectoRPGRTS/Assets/03_Scripts';names={'Chapter01Log','Chapter01Flow','PlayerSettlementTravel','ExpeditionPanel','GuidedIntroduction','DemoFlow','DemoFlow.SaveSlots','DemoFrontEnd.Refinement11','DemoFrontEnd.SaveBrowser','DemoSettlementPanel.Catalog','AdventurerGuideView','TutorialLessons','Tutorial122Context','UiEscapeRouter','TacticalGridView','CoreTacticalHud','RegionalMapView','LevelCelebrationView','LostCargoView','PlayerCommands','VerticalSliceHud','KingdomPanel.Preparation','KingdomPanel','KingdomFoundation','WorldV10','MineWorksites','TacticalBoard','TurnEncounter.Grid','CampaignGuidance','WorldExploration','EquipmentMerchant','CampRestSystem','Tutorial122NativeChecks','Tutorial122PlayerSmoke','Tutorial122Tests'}
rows=[]
for p in b.rglob('*.cs'):
 if p.stem not in names:continue
 for f in [p,p.with_suffix('.cs.meta')]:
  assert f.exists(),str(f)
  rows.append({'path':f.relative_to(r).as_posix(),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
(r/'ProyectoRPGRTS/Logs/Tutorial122/source-manifest.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');print('Frozen scoped source/metas:',len(rows))
p=r/'Docs/AI_STATE.md';s=p.read_text(encoding='utf-8-sig').replace('recorrido actual en reclutamiento.','recorrido completoI/RTS/molino184 comprobaciones PASS.').replace('V12.2 Core37 PASS','V12.2 Core55 PASS').replace('NUnit V1224/4 PASS.','NUnit25/25 dirigidas PASS (18tutorial/7economía).').replace('Pendiente prueba con Ilan.','Ilan/suministros47 PASS, cobro2alimentos único y seguimiento físico.').replace('Reanudar ChapterQA propio hasta RTS/molino; después PreparationQA, NavigationQA, convoy, regresión y build0.5.2.','Convoy49 PASS en copias pendientes/ambas opciones;48recorridos reales de4razas, economía34 PASS y flecha/sendero tras carga.\nBuild0.5.2 en curso. Reanudar windows-build.json → Invoke-WindowsQA.ps1 → ZIP/portátil; no sobrescribir0.5.1.');p.write_text(s,encoding='utf-8')
