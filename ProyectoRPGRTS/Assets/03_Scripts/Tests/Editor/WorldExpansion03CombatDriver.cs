using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Aethernia.Tests.Editor
{
    internal static class WorldExpansion03CombatDriver
    {
        internal static int Dodges;
        internal static IEnumerator HeroTurn(PrototypeDirector director,bool dodge=false)
        {
            var e=director.Encounter;if(!e.GroupActive||!e.Group.Current.Hero)yield break;
            var g=e.Group;var escaped=false;
            if(dodge&&g.BossTelegraphed&&Vector3.Distance(director.Hero.transform.position,g.BossTarget)<g.BossRadius+.3f)
            {
                e.EnableGrid();
                if(director.Session.State.ClassId=="monk")e.CampaignSkill("swift-step");
                var start=director.Hero.transform.position;
                var cells=new List<Vector3>();
                for(var x=-5;x<=5;x++)for(var z=-5;z<=5;z++)
                {
                    var p=new Vector3(Mathf.Round(start.x)+x,start.y,Mathf.Round(start.z)+z);
                    if(Vector3.Distance(p,g.BossTarget)>g.BossRadius+.4f&&Vector3.Distance(p,start)<=g.MovementRemaining+.1f)cells.Add(p);
                }
                foreach(var p in cells.OrderBy(p=>Vector3.Distance(p,start)))
                {
                    if(!e.Move(p))continue;
                    var until=Time.realtimeSinceStartup+10;yield return null;
                    while(e.GroupActive&&(e.GridMoving||director.Hero.IsMoving)&&Time.realtimeSinceStartup<until)yield return null;
                    escaped=Vector3.Distance(director.Hero.transform.position,g.BossTarget)>g.BossRadius+.15f;
                    if(escaped)Dodges++;break;
                }
            }
            if(!e.GroupActive)yield break;
            if(g.Current.Health<=10&&e.GroupRecover()){if(e.GroupActive)e.GroupEnd();yield break;}
            if(!e.Technique()&&!e.GroupAttack())
            {
                if(!escaped)
                {
                    e.GroupApproach();yield return UxExperienceRoute.Arrive(director.Hero);
                    if(e.GroupActive&&!e.Technique())e.GroupAttack();
                }
                else e.GroupGuard();
            }
            if(e.GroupActive)e.GroupEnd();
        }
    }
}
