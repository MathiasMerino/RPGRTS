using System;
using UnityEditor;
using UnityEngine;

namespace Aethernia.Editor.Environment
{
    public sealed class TripoEnvironmentWindow : EditorWindow
    {
        private string id="A01";
        private GameObject source,lod;
        private Material material;
        private Texture2D albedo,normal,mask;
        private float height=4,yaw,smoothness=.35f;
        private TripoFootprint footprint=TripoFootprint.Building;
        private Vector2 size=new(4,4);

        [MenuItem("Tools/Aethernia/Preparar entorno Tripo")]
        private static void ShowWindow()=>GetWindow<TripoEnvironmentWindow>("Entorno Tripo");

        private void OnGUI()
        {
            id=EditorGUILayout.TextField("ID del recurso",id);
            if(GUILayout.Button("Copiar e importar FBX original"))
            {
                var path=EditorUtility.OpenFilePanel("FBX de entorno","","fbx");
                if(!string.IsNullOrEmpty(path))Run(()=>source=TripoEnvironmentPipeline.CopyFbx(path,id));
            }
            source=(GameObject)EditorGUILayout.ObjectField("Modelo importado",source,typeof(GameObject),false);
            lod=(GameObject)EditorGUILayout.ObjectField("LOD reducido (opcional)",lod,typeof(GameObject),false);
            material=(Material)EditorGUILayout.ObjectField("Material URP común",material,typeof(Material),false);
            EditorGUILayout.Space();
            albedo=(Texture2D)EditorGUILayout.ObjectField("Color",albedo,typeof(Texture2D),false);
            normal=(Texture2D)EditorGUILayout.ObjectField("Normal",normal,typeof(Texture2D),false);
            mask=(Texture2D)EditorGUILayout.ObjectField("Metal R / suavidad A",mask,typeof(Texture2D),false);
            smoothness=EditorGUILayout.Slider("Suavidad",smoothness,0,1);
            using(new EditorGUI.DisabledScope(albedo==null))
                if(GUILayout.Button("Crear material URP"))Run(()=>material=TripoEnvironmentPipeline.CreateMaterial(id,albedo,normal,mask,smoothness));
            EditorGUILayout.Space();
            height=EditorGUILayout.FloatField("Altura (m)",height);
            yaw=EditorGUILayout.FloatField("Giro (°)",yaw);
            footprint=(TripoFootprint)EditorGUILayout.EnumPopup("Colisión",footprint);
            if(footprint!=TripoFootprint.VisualOnly)size=EditorGUILayout.Vector2Field("Huella X/Z (m)",size);
            using(new EditorGUI.DisabledScope(source==null))
                if(GUILayout.Button("Crear prefab local"))Run(()=>
                {
                    var prefab=TripoEnvironmentPipeline.SavePrefab(id,source,lod,material,height,yaw,footprint,size);
                    Selection.activeObject=prefab;
                    EditorGUIUtility.PingObject(prefab);
                });
        }

        private static void Run(Action action)
        {
            try{action();}
            catch(Exception ex){EditorUtility.DisplayDialog("Entorno Tripo",ex.Message,"Aceptar");}
        }
    }
}
