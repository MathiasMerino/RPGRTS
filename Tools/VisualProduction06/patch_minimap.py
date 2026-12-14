from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldExpansion03/RegionalMapView.cs');s=p.read_text(encoding='utf-8');s=s.replace('open.gameObject.SetActive(Ready()&&','var tactical=flow.IsPlaying&&!flow.Session.Paused&&(flow.Session.Mode==PrototypeMode.Rts||flow.Session.Mode==PrototypeMode.TurnCombat);open.interactable=!tactical;\n            open.gameObject.SetActive((Ready()||tactical)&&');p.write_text(s,encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldExpansion03/RegionalMiniMap.cs');s=p.read_text(encoding='utf-8')
s=s.replace('public sealed class RegionalMiniMap : MonoBehaviour','public sealed class RegionalMiniMap : MonoBehaviour,UnityEngine.EventSystems.IPointerClickHandler')
s=s.replace('TMP_Text label;', 'TMP_Text label,caption;\n        RectTransform[] tacticalDots;private readonly System.Collections.Generic.List<RtsUnitStatus> units=new(32);private Vector2 shownMin,shownMax;')
s=s.replace('caption.fontSize=16;caption.text=', 'view.caption=caption;caption.fontSize=16;caption.text=')
s=s.replace('view.heroDot=Dot(view.map,"You are here",9,new Color(.96f,.92f,.80f));','view.heroDot=Dot(view.map,"You are here",9,new Color(.96f,.92f,.80f));view.tacticalDots=new RectTransform[32];for(int n=0;n<32;n++){view.tacticalDots[n]=Dot(view.map,"Tactical unit "+n,6,Color.white);view.tacticalDots[n].gameObject.SetActive(false);}')
s=s.replace('label.text="N · "', 'shownMin=min;shownMax=max;caption.text="Mapa · M";\n            label.text="N · "')
needle='for(int i=0;i<landmarks.Length;i++)'
s=s.replace(needle,'''foreach(var dot in tacticalDots)dot.gameObject.SetActive(false);
            if(flow.Director.Rts.Active)
            {
                var war=flow.Director.Rts;var centre=war.ArenaOffset;
                min=new Vector2(centre.x-23,centre.z-23);max=new Vector2(centre.x+23,centre.z+23);shownMin=min;shownMax=max;
                label.text="N · CAMPO DE BATALLA";caption.text="Clic para centrar";Plot(heroDot,p,min,max);targetDot.gameObject.SetActive(false);
                foreach(var landmark in points)landmark.gameObject.SetActive(false);
                war.CopyStatus(units);int at=0;
                foreach(var u in units){if(u.Unit==null||u.Health<=0||at>=tacticalDots.Length)continue;var screen=Camera.main.WorldToViewportPoint(u.Unit.transform.position);if(u.Team!=0&&(screen.z<=0||screen.x<0||screen.x>1||screen.y<0||screen.y>1))continue;var dot=tacticalDots[at++];dot.GetComponent<UnityEngine.UI.Image>().color=u.Team==0?(u.Unit.IsSelected?new Color(1,.81f,.4f):new Color(.35f,.73f,.67f)):new Color(.83f,.30f,.23f);Plot(dot,u.Unit.transform.position,min,max);}
                return;
            }
            '''+needle)
s=s.replace('        static RectTransform Dot', '''        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData data)
        {
            if(flow==null||!flow.Director.Rts.Active||data.button!=UnityEngine.EventSystems.PointerEventData.InputButton.Left)return;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(map,data.position,data.pressEventCamera,out var local)||!map.rect.Contains(local))return;
            var at=new Vector3(Mathf.Lerp(shownMin.x,shownMax.x,Mathf.InverseLerp(6,map.rect.width-6,local.x)),0,Mathf.Lerp(shownMin.y,shownMax.y,Mathf.InverseLerp(-map.rect.height+6,-6,local.y)));
            flow.CameraRig.FollowTarget=null;flow.CameraRig.FocusOn(at);
        }
        static RectTransform Dot''')
p.write_text(s,encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/UxExperienceView.cs');s=p.read_text(encoding='utf-8').replace('(session.Chapter01!=null&&exploration)','(session.Chapter01!=null&&(exploration||mode==PrototypeMode.Rts||mode==PrototypeMode.Construction))');p.write_text(s,encoding='utf-8')
