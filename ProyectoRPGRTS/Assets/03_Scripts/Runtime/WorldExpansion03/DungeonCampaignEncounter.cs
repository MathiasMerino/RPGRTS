using UnityEngine;
namespace Aethernia
{
    public sealed partial class DungeonExpedition
    {
        public bool BeginCampaignEncounter(string fact,Vector3 centre,CampaignEncounterKind kind)
        {
            if(!Inside||Flow.Director.IsBusy||Flow.Session.Mode!=PrototypeMode.Exploration||Flow.Session.State.Facts.Contains(fact)||
                !fact.StartsWith("wge03:",System.StringComparison.Ordinal)||!Flow.Director.Save(Flow.SlotPath))return false;
            return BeginEncounter(fact,centre,kind==CampaignEncounterKind.Boss,kind);
        }
    }
}
