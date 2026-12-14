using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Animations;using Aethernia;using Aethernia.Editor.Characters;using P=Aethernia.Editor.Characters.AuthorPose;using Object=UnityEngine.Object;
public static class MasterV8AuthorOrc{
 const string D="Assets/LocalOnly/Tripo/MasterV8/OrcWarrior";
 static P Neutral()=>new P().Set(P.RHand,.13f,-.50f,.07f).Set(P.LHand,.11f,-.53f,.02f).Set(P.Curl,.35f,.35f,0);
 static P Crouch(float t){var low=Neutral().Set(P.HipsOff,0,-.34f,-.10f).Set(P.HipsRot,13,0,0).Set(P.Chest,5,0,0).Set(P.Head,-8,0,0).Set(P.LFoot,-.04f,0,.05f).Set(P.RFoot,.04f,0,.05f).Set(P.LHand,.18f,-.34f,.26f).Set(P.RHand,.18f,-.34f,.26f);return P.Timeline(t,(0,Neutral()),(.30f,low),(.68f,low),(1,Neutral()));}
 static P Interact(float t){var hello=Neutral().Set(P.Head,7,0,0).Set(P.RHand,.10f,-.15f,.32f).Set(P.RHandRot,-15,0,0).Set(P.Curl,.2f,.2f,0);return P.Timeline(t,(0,Neutral()),(.35f,hello),(.63f,hello),(1,Neutral()));}
 public static object Run(){
 if(Application.isPlaying)throw new Exception("Edit only");
 if(File.Exists(D+"/OrcWarrior_Playable.prefab"))throw new Exception("Preserve existing V8 authoring");
 Directory.CreateDirectory(D+"/Animation");AssetDatabase.Refresh();
 AnimationClip crouch,interact;
 using(var rig=new HumanoidPoseRig(AssetDatabase.LoadAssetAtPath<GameObject>(TripoWarriorPipeline.FbxPath))){crouch=rig.Bake(D+"/Animation/Crouch.anim",1.6f,false,Crouch);interact=rig.Bake(D+"/Animation/Interact.anim",1.2f,false,Interact);}
 const string source="Assets/LocalOnly/Tripo/CharacterV6/QualityPilot/OrcWarrior/ORC_Warrior_Equipped_Forward_Candidate.prefab";
 var old=AssetDatabase.LoadAssetAtPath<GameObject>(source).GetComponent<HumanoidAnimationDriver>().Profile;
 if(!AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(old.Controller),D+"/Animation/OrcWarrior.controller"))throw new Exception("Controller copy failed");
 var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(D+"/Animation/OrcWarrior.controller");var machine=controller.layers[0].stateMachine;
 var profile=Object.Instantiate(old);profile.name="OrcWarrior";profile.Controller=controller;profile.Crouch=crouch;profile.Interact=interact;
 profile.TurnLeft=AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorAnimationAuthor.Animations+"/Warrior_TurnLeft.anim");
 profile.TurnRight=AssetDatabase.LoadAssetAtPath<AnimationClip>(WarriorAnimationAuthor.Animations+"/Warrior_TurnRight.anim");
 foreach(var motion in Enum.GetValues(typeof(CharacterContextMotion)).Cast<CharacterContextMotion>()){
 var n=motion.ToString();controller.AddParameter(n,AnimatorControllerParameterType.Trigger);
 var state=machine.states.Select(x=>x.state).FirstOrDefault(s=>s.name==n)??machine.AddState(n);state.motion=profile.ContextClip(motion);state.writeDefaultValues=true;
 var enter=machine.AddAnyStateTransition(state);enter.hasExitTime=false;enter.duration=.10f;enter.canTransitionToSelf=false;enter.AddCondition(AnimatorConditionMode.If,0,n);enter.AddCondition(AnimatorConditionMode.Less,.05f,"Speed");enter.AddCondition(AnimatorConditionMode.IfNot,0,"Combat");enter.AddCondition(AnimatorConditionMode.IfNot,0,"Defeated");
 var back=state.AddTransition(machine.defaultState);back.hasExitTime=true;back.exitTime=.98f;back.duration=.1f;
 var move=state.AddTransition(machine.defaultState);move.hasExitTime=false;move.duration=.08f;move.AddCondition(AnimatorConditionMode.Greater,.05f,"Speed");
 }
 AssetDatabase.CreateAsset(profile,D+"/Animation/OrcWarrior.asset");
 var root=PrefabUtility.LoadPrefabContents(source);try{
 root.name="OrcWarrior_Playable";root.GetComponent<HumanoidAnimationDriver>().Configure(root.GetComponent<HumanoidVisualRig>(),profile);
 var prefab=PrefabUtility.SaveAsPrefabAsset(root,D+"/OrcWarrior_Playable.prefab");
 if(!CharacterVisualContract.CanUse(prefab,true,out var why,true))throw new Exception(why);
 AssetDatabase.SetLabels(prefab,new[]{"MASTER_V8","QA_CANDIDATE","ORC_WARRIOR"});
 }finally{PrefabUtility.UnloadPrefabContents(root);}
 AssetDatabase.SaveAssets();return new{prefab=D+"/OrcWarrior_Playable.prefab",contextClips=4,newlyAuthored=2,oldAssetsModified=false};
 }}