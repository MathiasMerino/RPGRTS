using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class ExpeditionPanel
    {
        private void BuildCompanionRoles(Transform parent)
        {
            if(Flow.Session.SettlementTravel==null)return;
            for(var i=0;i<3;i++)
            {
                var index=i;
                Add(parent,"tactic-"+i,"Rol",16+i*284,324,176,()=>Party.CycleTactic(index));
                Add(parent,"assist-"+i,"Manual",200+i*284,324,88,()=>Party.ToggleAssistance(index));
            }
        }
        private void RefreshCompanionRoles()
        {
            if(Flow.Session.SettlementTravel==null)return;
            var s=Flow.Session.State;
            for(var i=0;i<3;i++)
            {
                var exists=i<s.Companions.Count;
                var a=controls["tactic-"+i];var b=controls["assist-"+i];
                a.gameObject.SetActive(tab==0);b.gameObject.SetActive(tab==0);
                a.interactable=b.interactable=exists&&Party.AtCamp;
                a.GetComponentInChildren<TMPro.TMP_Text>().text=exists?PartyWorld.Tactic(s.Companions[i]):"Sin compañero";
                b.GetComponentInChildren<TMPro.TMP_Text>().text=exists&&s.Companions[i].Automatic?"Asistido":"Manual";
            }
        }
    }
}
