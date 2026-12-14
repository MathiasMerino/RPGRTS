namespace Aethernia
{
    public static partial class ProgressionOperations
    {
        public static bool KnownSkill(PrototypeState s,string id)=>id==s.ClassId+"-impact"||id==s.ClassId+"-discipline"||s.Facts.Contains("v11:features")&&id==s.ClassId+"-mastery"||ActiveDefinition(s,id)!=null;
        public static string BranchTitle(string cls,int branch)=>cls=="warrior"?new[]{"Armas","Defensa","Liderazgo"}[branch]:cls=="mage"?new[]{"Arcano","Elemental","Protección"}[branch]:new[]{"Disciplina","Agilidad","Espíritu"}[branch];
        public static string BranchEffect(string cls,int branch)=>branch==0?"+2 daño de técnica por rango":branch==1?"+2 PV máximos y +1 guardia por rango":cls=="mage"?"+1 defensa por rango":"+1 foco por rango";
    }
}
