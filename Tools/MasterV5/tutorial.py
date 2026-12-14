from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/GuidedIntroduction.cs'
s=p.read_text(encoding='utf-8-sig')
s=s.replace('"Funda y administra","Da una orden RTS"','"Construye tu base","Combate con criterio","Gestiona un edificio"')
s=s.replace('"Recoge ramas, abre un cofre o completa una entrega.","CONSTRUIR / B: coloca un edificio. E permite gestionarlo.","Selecciona una tropa y da una orden con clic derecho."','"Recolecta madera o alimentos, o completa una entrega.","B: elige un edificio y colócalo en tu territorio.","Realiza una acción RPG o da una orden a tus tropas.","Haz clic en un edificio para consultar sus acciones."')
s=s.replace('float walked;','float walked;\n        int resourceWood,resourceFood,resourceProduced,resourceDeliveries;bool resourcePending,suppliesSeen;\n        UnityEngine.UI.Image[] milestones;')
s=s.replace('16,174,360,142','16,174,360,150').replace('12,29,336,27','12,29,336,34').replace('12,60,336,42','12,66,336,44').replace('260,106,88,28','260,112,88,28')
s=s.replace('var skip=ui.Button','body.enableAutoSizing=true;body.fontSizeMin=14;body.fontSizeMax=16;title.enableAutoSizing=true;title.fontSizeMin=15;title.fontSizeMax=19;\n            milestones=new UnityEngine.UI.Image[Titles.Length];for(int i=0;i<Titles.Length;i++)milestones[i]=DemoWidgets.Fill(DemoWidgets.Rect(box,"Guide milestone "+i,12+i*39,132,33,3),ui.Gold,false);\n            var skip=ui.Button')
s=s.replace('flow.Director.Construction.BuildingSelected+=Managed;','flow.Director.Construction.BuildingSelected+=Managed;\n            flow.Director.Encounter.ActionResolved+=Fought;flow.Director.Encounter.GroupActionResolved+=Fought;')
s=s.replace('flow.Director.Construction.BuildingSelected-=Managed;','flow.Director.Construction.BuildingSelected-=Managed;\n            flow.Director.Encounter.ActionResolved-=Fought;flow.Director.Encounter.GroupActionResolved-=Fought;')
s=s.replace('step=0;while(step<5','resourceWood=observed.Wood;resourceFood=observed.Food;resourceProduced=observed.Demo?.Produced??0;resourceDeliveries=observed.Kingdom?.WorkCompleted??0;suppliesSeen=observed.Facts.Contains(Chapter01Log.Supplies);resourcePending=false;\n            step=0;while(step<Titles.Length')
s=s.replace('replay=false;step=5;','replay=false;step=Titles.Length;')
a=s.index('            else if(step==2)');b=s.index('        void Commanded',a)
s=s[:a]+'''            else if(step==2)
            {
                foreach(var point in FindObjectsByType<InteractionPoint>())
                    if(point.FactId==id&&point.TryGetComponent<WorldInteractable>(out var item)&&
                       (item.Kind==WorldInteractionKind.Materials||item.Kind==WorldInteractionKind.Store))
                        resourcePending=true;
            }
        }
        void Managed(int index){if(step==5&&index>=0)Complete(5);}
        void Fought(CombatFeedback data){if(step==4&&data.Result.Accepted&&data.Result.Actor==CombatSide.Player)Complete(4);}
'''+s[b:]
s=s.replace('            if(step==3&&session.Mode==PrototypeMode.Construction&&session.Construction.IsPlacing)\n                body.text="Clic izquierdo: colocar. Después selecciona el edificio con E.";','''            if(step==2)
            {
                bool gained=observed.Wood>resourceWood||observed.Food>resourceFood;
                if(resourcePending&&gained||(observed.Demo?.Produced??0)>resourceProduced||
                   (observed.Kingdom?.WorkCompleted??0)>resourceDeliveries||
                   gained&&!suppliesSeen&&observed.Facts.Contains(Chapter01Log.Supplies))Complete(2);
            }
            if(step==3&&observed.Buildings.Count>0)Complete(3);''')
s=s.replace('while(step<5','while(step<Titles.Length').replace('if(step>=5)','if(step>=Titles.Length)').replace('var visible=step<5','var visible=step<Titles.Length')
s=s.replace('step==4&&mode==PrototypeMode.Rts','step==4&&(mode==PrototypeMode.Rts||mode==PrototypeMode.TurnCombat)')
s=s.replace('{step+1} / 5','{step+1} / {Titles.Length}')
s=s.replace('body.text=nextStepAt>0?"Progreso confirmado en la partida.":Hints[step];','body.text=nextStepAt>0?"Acción confirmada.":step==3&&session.Construction.IsPlacing?"Clic izquierdo: colocar. Esc: cancelar.":Hints[step];\n            for(int i=0;i<milestones.Length;i++)milestones[i].color=i<step||i==step&&nextStepAt>0?ProductionUiSkin.Gold:new Color(.25f,.28f,.28f);')
assert 'cofre' not in s and 'step<5' not in s
p.write_text(s,encoding='utf-8')
print('Tutorial: six stages, no chest progression, original facts retained')
