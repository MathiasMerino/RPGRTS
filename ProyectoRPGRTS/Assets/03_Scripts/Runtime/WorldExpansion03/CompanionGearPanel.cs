using System.Text;
using TMPro;
using UnityEngine;
namespace Aethernia
{
    public sealed partial class ExpeditionPanel
    {
        private TMP_Text gearGuide;
        private void BuildCompanionGear(Transform parent)
        {
            if(Flow.Session.SettlementTravel==null)return;
            for(var i=0;i<3;i++)
            {
                var index=i;
                Add(parent,"gear-"+i,"Equipar elegido",16+i*284,432,176,()=>Party.EquipCompanion(index,SelectedGear));
                Add(parent,"strip-"+i,"Retirar",200+i*284,432,88,()=>Party.UnequipCompanion(index));
            }
            gearGuide=ui.Text(parent,"Companion equipment guide","",16,482,848,56,15);
        }
        private string SelectedGear=>Flow.GetComponent<ProgressionInventoryView>()?.SelectedId??"ration";
        private void RefreshCompanionGear()
        {
            if(gearGuide==null)return;var s=Flow.Session.State;
            gearGuide.gameObject.SetActive(tab==0);
            gearGuide.text="Equipo elegido en I: "+WorldOperations.ItemTitle(SelectedGear)+" · transfiere una unidad de la bolsa.\nRetirar devuelve primero el arma y después la protección. Viajar reúne al grupo.";
            for(var i=0;i<3;i++)
            {
                var exists=i<s.Companions.Count;var a=controls["gear-"+i];var b=controls["strip-"+i];
                a.gameObject.SetActive(tab==0);b.gameObject.SetActive(tab==0);
                a.interactable=exists&&CompanionEquipment.CanEquip(s,s.Companions[i],SelectedGear,Flow.Session.Rules,Party.AtCamp);
                b.interactable=exists&&Party.AtCamp&&WorldOperations.CanAdd(s,1)&&(!string.IsNullOrEmpty(s.Companions[i].MainWeapon)||!string.IsNullOrEmpty(s.Companions[i].BodyArmour));
            }
        }
        private string CompanionDescription(RecruitRecord c)
        {
            var p=TroopProgression.Profile(c,Party.Roles.Find(c.Role));
            return (string.IsNullOrEmpty(c.DisplayName)?p.Title:c.DisplayName)+" · "+p.Title+" Nv"+c.Level+" XP"+c.Experience+"/"+TroopProgression.MaximumCompanionExperience(Flow.Session.State)+
                " · "+c.Health+"/"+p.Health+"PV · daño"+p.Damage+" · "+p.Range+"m · "+(c.InParty?"activo":"reserva")+"\n"+
                PartyWorld.Tactic(c)+" · "+PartyWorld.Ability(c)+" · arma: "+(ItemCatalog.Find(c.MainWeapon)?.Title??"de rol")+
                " · protección: "+(ItemCatalog.Find(c.BodyArmour)?.Title??"de rol")+" ("+CompanionEquipment.Protection(c)+")";
        }
    }
}
