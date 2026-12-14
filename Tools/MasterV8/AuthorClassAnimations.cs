using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Animations;using Aethernia;using Aethernia.Editor.Characters;using P=Aethernia.Editor.Characters.AuthorPose;using Object=UnityEngine.Object;
public static class MasterV8ClassAnimations{
 const string D="Assets/LocalOnly/Tripo/MasterV8/SharedAnimations";
 static P Mage()=>new P().Set(P.HipsOff,0,-.02f,0).Set(P.RHand,.20f,-.34f,.24f).Set(P.LHand,.16f,-.27f,.20f).Set(P.Curl,.20f,.80f,0);
 static P Monk()=>new P().Set(P.HipsOff,0,-.07f,0).Set(P.HipsRot,2,10,0).Set(P.LFoot,-.03f,0,.16f).Set(P.RFoot,.03f,0,-.12f).Set(P.LHand,.03f,-.13f,.34f).Set(P.RHand,.03f,-.10f,.29f).Set(P.Curl,.95f,.95f,0);
 static P Cast(float t){var gather=Mage().Set(P.LHand,.23f,.02f,.33f).Set(P.Head,-5,0,0).Set(P.Chest,-3,-5,0);var release=Mage().Set(P.LHand,.08f,-.02f,.59f).Set(P.Chest,4,4,0).Set(P.Head,3,0,0);return P.Timeline(t,(0,Mage()),(.30f,gather),(.52f,release),(.75f,release),(1,Mage()));}
 static P Punch(float t){var right=Monk().Set(P.HipsRot,4,-15,0).Set(P.Chest,0,-9,0).Set(P.RHand,.01f,-.08f,.61f).Set(P.LHand,.01f,-.05f,.18f);var left=Monk().Set(P.HipsRot,4,24,0).Set(P.Chest,0,10,0).Set(P.LHand,.01f,-.08f,.62f).Set(P.RHand,.01f,-.06f,.18f);return P.Timeline(t,(0,Monk()),(.23f,right),(.40f,Monk()),(.62f,left),(.83f,Monk()),(1,Monk()));}
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Edit only");if(File.Exists(D+"/mage.asset"))throw new Exception("Preserve authored profiles");Directory.CreateDirectory(D);AssetDatabase.Refresh();
 var source=AssetDatabase.LoadAssetAtPath<HumanoidAnimationProfile>("Assets/LocalOnly/Tripo/MasterV8/OrcWarrior/Animation/OrcWarrior.asset");
 using(var rig=new HumanoidPoseRig(AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.FbxPath))){
 foreach(var cls in new[]{"mage","monk"}){
 Func<float,P> stance=t=>{var p=cls=="mage"?Mage():Monk();return p.Add(P.HipsOff,0,.006f*Mathf.Sin(t*Mathf.PI*2),0);};
 var idle=rig.Bake(D+"/"+cls+"_CombatIdle.anim",2f,true,stance);
 var attack=rig.Bake(D+"/"+cls+"_Attack.anim",cls=="mage"?1.25f:1.05f,false,cls=="mage"?(Func<float,P>)Cast:Punch);
 var defend=rig.Bake(D+"/"+cls+"_Defend.anim",2f,true,t=>stance(t).Add(P.LHand,0,.08f,.06f).Set(P.Head,4,0,0));
 if(!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source.Controller),D+"/"+cls+".controller"))throw new Exception("Controller copy failed");
 var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(D+"/"+cls+".controller");var profile=Object.Instantiate(source);profile.name=cls;profile.Controller=controller;profile.Attack=attack;profile.Defend=defend;
 var sm=controller.layers[0].stateMachine;foreach(var row in sm.states){var s=row.state;if(s.name=="Attack")s.motion=attack;if(s.name=="Defend")s.motion=defend;if(s.name=="IdleCombat")s.motion=idle;}
 AssetDatabase.CreateAsset(profile,D+"/"+cls+".asset");EditorUtility.SetDirty(controller);
 }}
 AssetDatabase.SaveAssets();return new{profiles=2,newClips=6,existingHumanRigReused=true,coreRulesChanged=false};
 }}