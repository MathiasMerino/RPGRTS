using System;
using UnityEngine;
using Object=UnityEngine.Object;
namespace Aethernia
{
    // La representación nunca crea controladores, modifica estadísticas o carga partidas.
    public static class CharacterVisualFactory
    {
        public static bool TryCreate(CharacterVisualCatalog catalog,string id,Transform parent,out CharacterVisualModel model,out GameObject source,out string failure,string raceId=null)
        {
            model=null;source=null;failure=null;var entry=catalog==null?null:catalog.FindEntry(id);if(entry==null)return false;
            var racial=catalog.RaceCandidate(id,raceId);
            if(racial!=null&&TryCreate(racial,parent,true,out model,out failure)){source=racial;return true;}
            GameObject previous=null;
            for(var i=0;i<4;i++)
            {
                var candidate=catalog.Candidate(entry,i,out var animated);if(candidate==null||candidate==previous)continue;previous=candidate;
                if(TryCreate(candidate,parent,animated,out model,out var reason)){source=candidate;return true;}
                failure=reason;
            }
            return false;
        }

        internal static bool TryCreate(GameObject candidate,Transform parent,bool animated,out CharacterVisualModel model,out string failure)
        {
            model=null;
            if(!CharacterVisualContract.CanUse(candidate,animated,out failure,true))return false;
            GameObject node=null;
            try
            {
                node=Object.Instantiate(candidate,parent,false);
                if(!CharacterVisualContract.CanUse(node,animated,out failure,true)){Discard(node);return false;}
                node.SetActive(true);
                model=node.GetComponent<CharacterVisualModel>();
                return true;
            }
            catch(Exception e)
            {
                failure=e.GetType().Name;
                if(node!=null)Discard(node);
                return false;
            }
        }
        private static void Discard(GameObject node){node.SetActive(false);if(Application.isPlaying)Object.Destroy(node);else Object.DestroyImmediate(node);}
    }
}
