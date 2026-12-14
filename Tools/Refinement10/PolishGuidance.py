from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME');assert Path.cwd().resolve()==root.resolve()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/RuntimeClassPreview.cs';s=p.read_text(encoding='utf-8')
s=s.replace('Light("Key",new Vector3(2,2.5f,3),5,','Light("Key",new Vector3(2,2.5f,3),1.3f,').replace('Light("Fill",new Vector3(-2,1.7f,1),2.5f,','Light("Fill",new Vector3(-2,1.7f,1),.6f,')
a=s.index('        private void Light(');b=s.index('        public void ShowClass(',a)
s=s[:a]+'''        private void Light(string name,Vector3 at,float intensity,Color color)
        {
            var go=new GameObject(name);go.transform.SetParent(studio.transform,false);go.transform.localPosition=at;
            var light=go.AddComponent<Light>();light.type=LightType.Directional;light.intensity=intensity;light.color=color;
            light.shadows=LightShadows.None;light.cullingMask=1<<31;
            light.transform.LookAt(studio.transform.position+Vector3.up*.95f);
        }
'''+s[b:]
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/CampaignMasterV8/MasterCampaignRules.cs';s=p.read_text(encoding='utf-8')
needle='            if(!Has(s,Prepared))'
idx=s.index(needle)
s=s[:idx]+'''            if(!Has(s,Prepared)&&s.Kingdom.Level<3)return "FORTALECE EL REINO\\nEn tu territorio, abre Reino (K): "+(s.Kingdom.Level<2?"asciende a nivel 2 y mejora Centro, Cuartel y edificios.":"mejora Centro, Cuartel y los edificios requeridos.")+" Consulta los costes en K y asciende a nivel 3 antes de preparar la defensa.";
'''.replace('\\n','\\\\n')+s[idx:]
# The inserted C# string uses a literal escape, not a newline within a string.
s=s.replace('defensa.";\\\\n            if','defensa.";\n            if')
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/CampaignMasterV8/CampaignGuidance.cs';s=p.read_text(encoding='utf-8')
s=s.replace('if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared))','if(s.Facts.Contains(MasterCampaignRules.Four)&&!s.Facts.Contains(MasterCampaignRules.Prepared)&&s.Kingdom.Level>=3)')
s=s.replace('if(Has(KingdomEvolutionOps.FinalReward))destination=','if(Has(MasterCampaignRules.Four)&&!Has(MasterCampaignRules.Prepared)&&s.Kingdom.Level<3)destination=origin;\n            else if(Has(KingdomEvolutionOps.FinalReward))destination=')
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Kingdom/KingdomFoundation.cs';s=p.read_text(encoding='utf-8')
s=s.replace('Su identidad es provisional. No ocupar\u00e1 una plaza de tu ej\u00e9rcito.','No ocupar\u00e1 una plaza de tu ej\u00e9rcito. Controlar\u00e1s sus turnos; puedes activar Asistencia en Compa\u00f1eros desde tu territorio.')
s=s.replace('Ilan se ha unido. Selecciona tus acompa\u00f1antes en COMPA\u00d1EROS.','Ilan se ha unido. Controla sus turnos o activa Asistencia en Compa\u00f1eros desde tu territorio.')
p.write_text(s,encoding='utf-8')
print('Clear existing level-3 prerequisite and companion controls; no progression rules or rewards changed.')
