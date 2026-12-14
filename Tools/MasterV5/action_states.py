from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
r=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=r/'Kingdom/KingdomPanel.Contextual.cs';s=p.read_text(encoding='utf-8')
s=s.replace('b.interactable=available;b.onClick.RemoveAllListeners();','ProductionUiSkin.Button(b);b.GetComponentInChildren<TMP_Text>().color=ProductionUiSkin.Text;b.interactable=available;b.onClick.RemoveAllListeners();')
old='error??role.Health+" PV · daño "+role.Damage+" · "+Rules.PopulationCost(role.Id)+" plaza · "+CampaignKingdomOperations.Training(State,Rules)+" s");}'
new='''error??role.Health+" PV · daño "+role.Damage+" · "+Rules.PopulationCost(role.Id)+" plaza · "+CampaignKingdomOperations.Training(State,Rules)+" s");
                    if(error!=null){var colors=contextButtons[i].colors;colors.normalColor=new Color(.52f,.55f,.55f);colors.highlightedColor=new Color(.72f,.66f,.52f);contextButtons[i].colors=colors;var caption=contextButtons[i].GetComponentInChildren<TMP_Text>();caption.color=ProductionUiSkin.Muted;caption.text="× "+caption.text;}}'''
assert old in s;s=s.replace(old,new)
p.write_text(s,encoding='utf-8')
p=r/'Demo/UxExperienceView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('"Descanso: +"+camp.RestHealing+" PV por personaje herido.\\n"+uses+" descansos posibles con los recursos actuales.\\nSolo en campamento; conserva el coste y duración actuales."','(camp.RestHealing>0?"Recupera "+camp.RestHealing+" PV del héroe.":"Tu salud está completa.")+"\\nCoste: "+camp.RestCost+" alimento · "+Mathf.Max(.1f,camp.Rules.ShortRestSeconds).ToString("0.#")+" s.\\n"+uses+" descansos según tus raciones. Solo en campamento."')
s=s.replace('"Solo en campamento":$"Descansar · +{camp.RestHealing} PV"','"Solo en campamento":camp.RestHealing==0?"Salud completa":$"Descansar · +{camp.RestHealing} PV"')
p.write_text(s,encoding='utf-8')
print('Availability and actual rest cost visible without changing rules')
