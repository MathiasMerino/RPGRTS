from pathlib import Path
r=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=r/'Kingdom/KingdomPanel.cs';s=p.read_text(encoding='utf8');needle='open=ui.Button(host,"Open kingdom","Reino · K",1132,610,132,38,Open);';assert needle in s;s=s.replace(needle,'''open=ui.Button(host,"Open kingdom","Reino · K",0,0,218,38,Open);
            var access=(RectTransform)open.transform;
            access.anchorMin=access.anchorMax=access.pivot=new Vector2(1,0);
            access.anchoredPosition=new Vector2(-16,62);
            Aethernia21Skin.Apply(access);''');p.write_text(s,encoding='utf8')
p=r/'UI/MedievalHudView.cs';s=p.read_text(encoding='utf8');needle='HeroName.text=s.Name+" · "+p.Title+(s.ProgressionRevision==1?" · Nv"+s.HeroLevel:"");';assert needle in s;s=s.replace(needle,'''var race=session.Rules.Civilizations?.Race(s.RaceId)?.Title;
            HeroName.text=s.Name+(string.IsNullOrEmpty(race)?"":" · "+race)+" · "+p.Title+(s.ProgressionRevision==1?" · Nv"+s.HeroLevel:"");
            HeroName.resizeTextForBestFit=true;HeroName.resizeTextMinSize=12;HeroName.resizeTextMaxSize=18;''');p.write_text(s,encoding='utf8')
p=r/'WorldExpansion03/CampaignFormationView.cs';s=p.read_text(encoding='utf8');s=s.replace('text.text=$"FORMACIÓN · {r.SelectedAllies} seleccionados"','text.text=$"FORMACIÓN · {r.SelectedAllies} tropas"')
s=s.replace('compact.GetComponentInChildren<TMP_Text>().color=flow.Session.State.Campaign03.Formation==0?new Color(.92f,.76f,.47f):Color.white;','SetSelected(compact,flow.Session.State.Campaign03.Formation==0);')
s=s.replace('line.GetComponentInChildren<TMP_Text>().color=flow.Session.State.Campaign03.Formation==1?new Color(.92f,.76f,.47f):Color.white;','SetSelected(line,flow.Session.State.Campaign03.Formation==1);')
s=s.replace('        private void Update()','''        private static void SetSelected(UnityEngine.UI.Button button,bool selected)
        {
            var colors=button.colors;
            colors.normalColor=selected?new Color(.40f,.30f,.13f):Color.white;
            colors.highlightedColor=new Color(.65f,.51f,.29f);
            colors.pressedColor=new Color(.31f,.25f,.14f);
            button.colors=colors;
            button.GetComponentInChildren<TMP_Text>().color=selected?new Color(1,.86f,.57f):new Color(.91f,.87f,.76f);
        }
        private void Update()''');p.write_text(s,encoding='utf8')
print('HUD anchors and formation states patched')
