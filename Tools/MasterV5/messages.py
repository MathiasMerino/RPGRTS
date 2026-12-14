from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
r=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=r/'Kingdom/KingdomPanel.Contextual.cs';s=p.read_text(encoding='utf-8')
s=s.replace('contextActions,contextTip,strategicRoot','contextActions,strategicRoot').replace('contextHeading,tipText,strategicGoal','contextHeading,strategicGoal')
s=s.replace('KingdomActionHint[] contextHints=new KingdomActionHint[6]','HudHoverHint[] contextHints=new HudHoverHint[6]')
s=s.replace('b.gameObject.AddComponent<KingdomActionHint>();contextHints[i].Owner=this','HudHoverHint.Attach(b,flow)')
a=s.index('            var tip=DemoWidgets.Rect(');b=s.index('            var strategic=',a);s=s[:a]+s[b:]
s=s.replace('ShowContextHint(null);','')
a=s.index('        public void ShowContextHint(');b=s.index('        private void TickContextual()',a);s=s[:a]+s[b:]
a=s.index('    public sealed class KingdomActionHint:');s=s[:a]+'}\n'
p.write_text(s,encoding='utf-8')
p=r/'Demo/UxExperienceView.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('private void LateUpdate()','private HudHoverHint restHint;\n        private void LateUpdate()')
s=s.replace('var uses=camp.RestUses;','var uses=camp.RestUses;restHint??=HudHoverHint.Attach(shortRest,Flow);restHint.Description="Descanso: +"+camp.RestHealing+" PV por personaje herido.\\n"+uses+" descansos posibles con los recursos actuales.\\nSolo en campamento; conserva el coste y duración actuales.";')
s=s.replace('$"Descanso · +{camp.RestHealing} PV · {uses} {(uses==1?"uso":"usos")}"','$"Descansar · +{camp.RestHealing} PV"')
p.write_text(s,encoding='utf-8')
p=r/'Kingdom/KingdomManagementWorld.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('"Level milestone",0,0,620,118','"Level milestone",0,0,480,82').replace('new Vector2(0,-126)','new Vector2(0,-78)')
s=s.replace('18,9,584,100,21','14,7,452,68,17').replace('caption.alignment=TextAlignmentOptions.Center;','caption.enableAutoSizing=true;caption.fontSizeMin=14;caption.fontSizeMax=17;caption.alignment=TextAlignmentOptions.Center;')
a=s.index('            notices.Enqueue($"¡NIVEL');b=s.index('            LevelNotices++;',a)
s=s[:a]+'''            notices.Enqueue($"NIVEL {newLevel} · {s.Experience} XP\\n+{growth.HealthPerLevel*(newLevel-oldLevel)} PV máximos · {ProgressionOperations.AvailablePoints(s)} puntos · C: habilidades"+
                (oldLevel<2&&newLevel>=2?"\\nTécnica de clase desbloqueada.":""));
'''+s[b:]
s=s.replace('if(flow.Session.WorldUiOpen||flow.Session.Paused)','if(flow.Session.WorldUiOpen||flow.Session.Paused||flow.Session.Mode!=PrototypeMode.Exploration||flow.GetComponent<KingdomPanel>()?.ContextualOpen==true)')
p.write_text(s,encoding='utf-8')
print('Shared cached tooltips; concise rest and level notices')
