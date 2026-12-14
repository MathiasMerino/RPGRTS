using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
namespace Aethernia
{
    // Reads the existing RTS selection; all orders still go through RtsBattleController.
    public sealed class ProductionRtsSelectionView:MonoBehaviour
    {
        public DemoFlow Flow;private GameObject panel;private TMP_Text title,detail;private UnityEngine.UI.Image portrait;
        private readonly List<RtsUnitStatus> units=new(24);private float drawAt;
        private void Start()
        {
            var ui=Flow.Front.CreateWidgets();var rect=DemoWidgets.Rect(Flow.ExistingHud.transform,"RTS selected force",0,0,394,90);
            rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.zero;rect.anchoredPosition=new Vector2(16,156);panel=rect.gameObject;ui.Surface(rect,new Color(.06f,.08f,.09f,.98f));
            portrait=ProductionUiSkin.Icon(rect,"Selected hero portrait",null,10,10,58);
            title=ui.Text(rect,"Selection title","",80,6,300,30,16,TypographyRole.Heading);title.color=ProductionUiSkin.Gold;
            detail=ui.Text(rect,"Selection details","",80,40,300,42,14);detail.enableAutoSizing=true;detail.fontSizeMin=12;detail.fontSizeMax=14;
            var order=Flow.ExistingHud.transform.Find("RTS accepted order") as RectTransform;if(order!=null)order.anchoredPosition=new Vector2(16,248);
            panel.SetActive(false);
        }
        private void LateUpdate()
        {
            if(panel==null)return;bool visible=Flow.IsPlaying&&Flow.Director.Rts.Active&&!Flow.Session.Paused&&!Flow.Session.WorldUiOpen;panel.SetActive(visible);if(!visible||Time.unscaledTime<drawAt)return;drawAt=Time.unscaledTime+.15f;
            Flow.Director.Rts.CopyStatus(units);var selected=units.Where(u=>u.Team==0&&u.Unit!=null&&u.Unit.IsSelected&&u.Health>0).ToArray();
            portrait.sprite=selected.Any(u=>u.Hero)?ProductionUiSkin.Head(Flow.Session.State.RaceId,Flow.Session.State.ClassId):ProductionUiSkin.Item("guard");portrait.enabled=portrait.sprite!=null;
            title.text=selected.Length==0?"SIN SELECCIÓN":selected.Length==1?(selected[0].Hero?Flow.Session.State.Name:selected[0].Role):selected.Length+" UNIDADES";
            detail.text=selected.Length==0?"Clic o arrastra sobre tus tropas.":selected.Sum(u=>u.Health)+" / "+selected.Sum(u=>u.Maximum)+" PV\n"+string.Join(" · ",selected.GroupBy(u=>u.Hero?"Héroe":u.Role).Select(g=>g.Count()+" "+g.Key));
        }
    }
}
