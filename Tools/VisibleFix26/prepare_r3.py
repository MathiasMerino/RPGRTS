from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r.resolve()
p=r/'Tools/VisibleFix26/CharacterCheck.cs';s=p.read_text(encoding='utf-8')
needle='Check(f.Session.State.RaceId==race&&f.Session.State.ClassId==cls,"identity persists");'
if 'native resume fixture' not in s:
 s=s.replace(needle,needle+'\n Check(PrototypeSaveStore.Save("Logs/VisibleFix26/qa-"+race+"-"+cls+".json",f.Session.State,f.Session.Rules),"native resume fixture "+race+" "+cls);')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Validation/WindowsPlayable01Route.cs';s=p.read_text(encoding='utf-8-sig')
needle='        public static IEnumerator Resume(DemoFlow f)'
helper='''        static void CheckRacialVisual(DemoFlow f)
        {
            var state=f.Session.State;if(state.RaceId!="elf"&&state.RaceId!="dwarf")return;
            var model=f.Director.Hero.GetComponent<CharacterVisualPresenter>().Model;
            var id=model==null?null:model.GetComponent<RacialVisualIdentity>();
            Check(id!=null&&id.RaceId==state.RaceId&&id.ClassId==state.ClassId,"native racial FBX candidate "+state.RaceId+" "+state.ClassId);
            var rig=model.GetComponent<HumanoidVisualRig>();Check(rig!=null&&rig.IsUsable&&rig.Animator.avatar.isHuman,"native racial Humanoid");
            Check(model.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterials.All(m=>m!=null&&m.shader.isSupported)),"native racial materials supported");
            var bounds=new Bounds();var first=true;
            foreach(var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh=new Mesh();renderer.BakeMesh(mesh);
                foreach(var vertex in mesh.vertices){var point=renderer.transform.TransformPoint(vertex);if(first){bounds=new Bounds(point,Vector3.zero);first=false;}else bounds.Encapsulate(point);}
                UnityEngine.Object.Destroy(mesh);
            }
            Check(!first&&bounds.size.y>id.HeightMeters*.9f&&bounds.size.y<id.HeightMeters*1.12f,"native animated racial height "+bounds.size.y.ToString("F3")+"m");
        }
'''
if 'static void CheckRacialVisual' not in s:s=s.replace(needle,helper+needle)
needle='            var actual=f.Session.State;'
if 'CheckRacialVisual(f);' not in s:s=s.replace(needle,needle+'\n            yield return UxExperienceRoute.Wait(.25f);CheckRacialVisual(f);')
p.write_text(s,encoding='utf-8')
p=r/'Tools/VisibleFix26/Build.cs';s=p.read_text(encoding='utf-8')
if 'object R3()' not in s:s=s.replace('static object Build(string folder){','public static object R3()=>Build("Aethernia_FullPower26_R3");\n static object Build(string folder){')
s=s.replace('(folder.EndsWith("_R2")?"build-r2":"build")','(folder.EndsWith("_R3")?"build-r3":folder.EndsWith("_R2")?"build-r2":"build")')
s=s.replace('(folder.EndsWith("_R2")?"build-r2-messages":"build-messages")','(folder.EndsWith("_R3")?"build-r3-messages":folder.EndsWith("_R2")?"build-r2-messages":"build-messages")')
p.write_text(s,encoding='utf-8')
print('R3 build entry, six Editor snapshots and opt-in native racial/avatar/material/animated-height assertions prepared')
