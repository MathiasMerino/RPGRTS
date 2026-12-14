from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Tutorial12/AdventurerGuideView.cs');s=p.read_text(encoding='utf-8-sig').replace('UnityEngine.UI.Button pathButton;', 'UnityEngine.UI.Button pathButton;UnityEngine.UI.Image[] borders;')
s=s.replace('outline.useGraphicAlpha=false;highlight.gameObject.SetActive(false);','outline.enabled=false;CreateBorders();highlight.gameObject.SetActive(false);')
s=s.replace('var outline=highlight.GetComponent<UnityEngine.UI.Outline>();outline.effectColor=new Color(ui.Gold.r,ui.Gold.g,ui.Gold.b,.65f+.3f*Mathf.Sin(Time.unscaledTime*4));','foreach(var border in borders)border.color=new Color(ui.Gold.r,ui.Gold.g,ui.Gold.b,.65f+.3f*Mathf.Sin(Time.unscaledTime*4));')
needle='        void BuildSettings()'
insert='''        void CreateBorders()
        {
            borders=new UnityEngine.UI.Image[4];
            for(int i=0;i<4;i++){
                var r=new GameObject("Guide border "+i,typeof(RectTransform),typeof(UnityEngine.UI.Image)).GetComponent<RectTransform>();r.SetParent(highlight,false);
                if(i<2){float y=i==0?1:0;r.anchorMin=new Vector2(0,y);r.anchorMax=new Vector2(1,y);r.pivot=new Vector2(.5f,y);r.sizeDelta=new Vector2(0,3);}
                else{float x=i==2?0:1;r.anchorMin=new Vector2(x,0);r.anchorMax=new Vector2(x,1);r.pivot=new Vector2(x,.5f);r.sizeDelta=new Vector2(3,0);}
                r.anchoredPosition=Vector2.zero;var image=r.GetComponent<UnityEngine.UI.Image>();image.color=ui.Gold;image.raycastTarget=false;borders[i]=image;
            }
        }
'''
assert needle in s;s=s.replace(needle,insert+needle);p.write_text(s,encoding='utf-8')
