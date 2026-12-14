using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class MasterV5ElfFacingQA{
const string Dir="Logs/MasterV5/";static List<string> checks=new();static List<object> rows=new();
static void Check(bool ok,string t){File.AppendAllText(Dir+"elf-facing-checks.txt",(ok?"PASS ":"FAIL ")+t+"\n");if(!ok)throw new Exception(t);checks.Add(t);}
static async Task Shot(DemoFlow f,string name){bool done=false;IEnumerator Capture(){yield return DemoPlayerCapture.Save(Dir+name+".png",1920,1080);done=true;}f.StartCoroutine(Capture());while(!done)await Task.Delay(40);}
static float Distance(Mesh m,Vector3[] before){var now=m.vertices;return now.Select((v,i)=>(v-before[i]).sqrMagnitude).Max();}
public static async Task<object> Run(){
var f=Object.FindAnyObjectByType<DemoFlow>();Check(Application.isPlaying,"actual main Play");f.SlotPath=Path.GetFullPath(Dir+"qa-elf-pilot.json");f.Director.SavePathOverride=f.SlotPath;Check(f.StartNew("Piloto elfo","warrior","human"),"human class start");f.CompleteIntro();f.Session.Paused=false;await Task.Delay(300);f.GetComponent<GuidedIntroduction>().Skip();f.ExistingHud.ClosePanels();f.Director.Hero.Warp(new Vector3(-48,0,3));f.Director.Hero.Stop();
var actor=f.Director.Hero;var presenter=actor.GetComponent<CharacterVisualPresenter>();var human=presenter.Model;human.gameObject.SetActive(false);
var elf=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LocalOnly/Tripo/MasterV5/ElfWarrior/ElfWarrior_Forward_Candidate.prefab"));elf.transform.position=actor.transform.position;
var facing=new GameObject("Visual facing correction").transform;facing.SetParent(elf.transform,false);var bd=elf.GetComponent<HumanoidAnimationDriver>().Rig.Animator.transform;bd.SetParent(facing,false);facing.localRotation=Quaternion.Euler(0,180,0);var d=elf.GetComponent<HumanoidAnimationDriver>();d.enabled=false;var a=d.Rig.Animator;a.enabled=false;
Check(a.avatar.isHuman&&a.avatar.isValid,"new real Humanoid valid");
d.Profile.Idle.SampleAnimation(a.gameObject,0);Check(elf.GetComponentsInChildren<SkinnedMeshRenderer>().All(s=>s.bones.All(x=>x!=null)),"no missing skin bones");
var baked=new Mesh();var skin=elf.GetComponentInChildren<SkinnedMeshRenderer>();skin.BakeMesh(baked,false);var neutral=baked.vertices;var edges=baked.triangles;
var originalEdge=Enumerable.Range(0,edges.Length/3).SelectMany(t=>new[]{(edges[t*3],edges[t*3+1]),(edges[t*3+1],edges[t*3+2]),(edges[t*3+2],edges[t*3])}).Distinct().ToArray();
foreach(var motion in Enum.GetValues(typeof(CharacterMotion)).Cast<CharacterMotion>()){
var clip=d.Profile.Clip(motion);Check(clip!=null,"existing clip "+motion);float maxStretch=0;float movement=0;Vector3 dimensions=Vector3.zero;
for(int frame=0;frame<9;frame++){clip.SampleAnimation(a.gameObject,clip.length*frame/8f);skin.BakeMesh(baked,false);var v=baked.vertices;Check(v.All(p=>float.IsFinite(p.x)&&float.IsFinite(p.y)&&float.IsFinite(p.z)),"finite vertices "+motion+" "+frame);movement=Mathf.Max(movement,Distance(baked,neutral));foreach(var e in originalEdge){float l=Vector3.Distance(neutral[e.Item1],neutral[e.Item2]);if(l<.004f)continue;maxStretch=Mathf.Max(maxStretch,Vector3.Distance(v[e.Item1],v[e.Item2])/l);}dimensions=Vector3.Max(dimensions,baked.bounds.size);}
rows.Add(new{motion=motion.ToString(),maxStretch,movement,dimensions=dimensions.ToString()});Check(dimensions.magnitude<4.0f,"pose bounded "+motion);
clip.SampleAnimation(a.gameObject,clip.length*(motion==CharacterMotion.Defeat?.82f:.4f));
var target=elf.transform.position+Vector3.up*.85f;f.CameraRig.enabled=false;Camera.main.orthographic=true;Camera.main.orthographicSize=1.55f;Camera.main.transform.SetPositionAndRotation(target+new Vector3(2.8f,1.6f,4f),Quaternion.LookRotation(new Vector3(-2.8f,-1.6f,-4f)));await Task.Delay(60);await Shot(f,"elf-facing-"+motion);
}
d.Profile.Idle.SampleAnimation(a.gameObject,0);
human.gameObject.SetActive(true);human.transform.position+=Vector3.left*1.25f;elf.transform.position+=Vector3.right*1.25f;
var hd=human.GetComponent<HumanoidAnimationDriver>();hd.enabled=false;hd.Rig.Animator.enabled=false;hd.Profile.Idle.SampleAnimation(hd.Rig.Animator.gameObject,0);
var centre=actor.transform.position+Vector3.up*.9f;Camera.main.orthographicSize=1.85f;Camera.main.transform.SetPositionAndRotation(centre+new Vector3(0,1.7f,5f),Quaternion.LookRotation(new Vector3(0,-1.7f,-5f)));await Shot(f,"elf-facing-human-comparison");
human.transform.localPosition=Vector3.zero;hd.enabled=true;Object.Destroy(elf);Object.Destroy(baked);f.CameraRig.enabled=true;
File.WriteAllText(Dir+"elf-facing-result.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=checks.Count,checks,rows,published=false,limits="Nine sampled frames per existing clip; bounded pose and finite vertex checks do not certify topology, skin penetration or human artistic acceptance."},Newtonsoft.Json.Formatting.Indented));return new{passed=checks.Count,rows,published=false};}}
