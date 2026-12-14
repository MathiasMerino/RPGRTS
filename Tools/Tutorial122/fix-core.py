from pathlib import Path
import subprocess
r=Path.cwd();b=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
extra=['UI/VerticalSliceHud.cs','UI/CoreTacticalHud.cs','UI/LostCargoView.cs','UI/LevelCelebrationView.cs','WorldV10/EquipmentMerchant.cs','WorldV10/CampRestSystem.cs','WorldExpansion03/RegionalMapView.cs','Interaction/WorldExploration.cs']
subprocess.run(['python','Tools/aeth-local.py','backup',*[str((b/p).relative_to(r)) for p in extra]],check=True)
p=b/'WorldV10/WorldV10.cs';s=p.read_text(encoding='utf-8-sig').replace('r is ParticleSystemRenderer||','r is ParticleSystemRenderer||r is LineRenderer||');p.write_text(s,encoding='utf-8')
p=b/'Expeditions/ExpeditionPanel.cs';s=p.read_text(encoding='utf-8-sig').replace('public IReadOnlyDictionary<string,Button> Controls=>controls;','public IReadOnlyDictionary<string,Button> Controls=>controls;\n        public bool IsOpen=>window!=null&&window.activeSelf;')
s=s.replace('window.SetActive(true);Flow.Session.WorldUiOpen=true;}', 'window.SetActive(true);Flow.Session.WorldUiOpen=true;Flow.Session.NotifyLearning("party");}')
p.write_text(s,encoding='utf-8')
p=b/'Demo/GuidedIntroduction.cs';s=p.read_text(encoding='utf-8-sig').replace('bool open=group!=null&&group.Controls.TryGetValue("regroup-v11",out var button)&&button.gameObject.activeInHierarchy;','bool open=group?.IsOpen==true;')
s=s.replace('flow=source;view=', 'flow=source;if(flow.GetComponent<WorldV10>()!=null)(flow.GetComponent<UiEscapeRouter>()??flow.gameObject.AddComponent<UiEscapeRouter>()).Configure(flow);view=')
p.write_text(s,encoding='utf-8')
# Disable only the legacy Escape paths while the main scene's router owns the key.
files=['Kingdom/KingdomPanel.cs','WorldV10/EquipmentMerchant.cs','WorldV10/CampRestSystem.cs','Demo/DemoFrontEnd.Refinement11.cs','Interaction/WorldExploration.cs','Tutorial12/AdventurerGuideView.cs','Expeditions/ExpeditionPanel.cs','WorldExpansion03/RegionalMapView.cs','UI/CoreTacticalHud.cs','UI/LevelCelebrationView.cs','UI/LostCargoView.cs']
for file in files:
 p=b/file;s=p.read_text(encoding='utf-8-sig')
 for expr in ['UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame==true','UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame!=true','Keyboard.current?.escapeKey.wasPressedThisFrame==true','Keyboard.current?.escapeKey.wasPressedThisFrame!=true','Keyboard.current.escapeKey.wasPressedThisFrame']:
  if expr.endswith('!=true'):s=s.replace(expr,'!UiEscapeRouter.LegacyPressed')
  else:s=s.replace(expr,'UiEscapeRouter.LegacyPressed')
 p.write_text(s,encoding='utf-8')
p=b/'Exploration/PlayerCommands.cs';s=p.read_text(encoding='utf-8-sig').replace('private void OnCancelPlacement(InputAction.CallbackContext context)\n        {','private void OnCancelPlacement(InputAction.CallbackContext context)\n        {\n            if(UiEscapeRouter.Active!=null){UiEscapeRouter.Active.Handle();primaryPointer=secondaryPointer=null;return;}');p.write_text(s,encoding='utf-8')
p=b/'UI/VerticalSliceHud.cs';s=p.read_text(encoding='utf-8-sig');i=s.index('private void ClosePerformed');print(s[i:i+450]);p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/AdventurerGuideView.cs';s=p.read_text(encoding='utf-8-sig').replace('public bool Visible=>box!=null&&box.gameObject.activeSelf;', 'public bool SettingsOpen=>settings!=null&&settings.activeSelf;public bool Visible=>box!=null&&box.gameObject.activeSelf;');p.write_text(s,encoding='utf-8')
p=b/'Demo/DemoFlow.cs';s=p.read_text(encoding='utf-8-sig').replace('if(!Director.Rts.TacticalBattle)Director.Hero.Stop();','if(Session.Mode==PrototypeMode.Exploration)Director.Hero.Stop();');p.write_text(s,encoding='utf-8')
