using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Aethernia.Editor.Environment
{
    // Editor-only access and staging for the isolated review. Never added to a build or production scene.
    [InitializeOnLoad]
    public static class VisualTransformation10Menu
    {
        const string ScenePath="Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Transformation_10.unity";
        static DateTime deadline;
        static int zoomAfterFrame=-1;
        static VisualTransformation10Menu(){EditorApplication.playModeStateChanged+=Changed;}
        [MenuItem("Tools/Aethernia/Open Visual Transformation 10")]
        public static void Open()
        {
            if(EditorApplication.isPlaying){Debug.LogWarning("Sal de Play Mode antes de abrir otra escena.");return;}
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ScenePath);
            Selection.activeObject=AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }
        static void Changed(PlayModeStateChange state)
        {
            EditorApplication.update-=Enter;
            if(state!=PlayModeStateChange.EnteredPlayMode||SceneManager.GetActiveScene().path!=ScenePath)return;
            deadline=DateTime.UtcNow.AddSeconds(30);zoomAfterFrame=-1;EditorApplication.update+=Enter;
        }
        static void Enter()
        {
            if(!Application.isPlaying||DateTime.UtcNow>deadline){EditorApplication.update-=Enter;return;}
            var flow=UnityEngine.Object.FindAnyObjectByType<DemoFlow>();
            if(flow==null||flow.Director==null||flow.Director.Hero==null||flow.Session==null||Time.frameCount<3)return;
            if(zoomAfterFrame<0)
            {
                var folder=Path.GetFullPath("Logs/VisualTransform10");Directory.CreateDirectory(folder);
                flow.SlotPath=Path.Combine(folder,"Interactive-preview.json");flow.Director.SavePathOverride=flow.SlotPath;
                if(!flow.StartNew("Visita visual","warrior","human")){EditorApplication.update-=Enter;return;}
                flow.CompleteIntro();
                if(NavMesh.SamplePosition(new Vector3(-21.5f,.4f,-5.5f),out var nav,3,NavMesh.AllAreas))flow.Director.Hero.Warp(nav.position);
                flow.CameraRig.FollowTarget=flow.Director.Hero;flow.CameraRig.SetRegion(Vector3.zero);
                zoomAfterFrame=Time.frameCount+3;
            }
            else if(Time.frameCount>=zoomAfterFrame)
            {flow.CameraRig.SetZoom(10.5f);flow.CameraRig.FocusOn(flow.Director.Hero.transform.position);EditorApplication.update-=Enter;}
        }
    }
}
