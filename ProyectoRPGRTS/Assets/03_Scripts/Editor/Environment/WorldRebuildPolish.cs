using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public static partial class WorldRebuildAuthor
    {
        public static void RefineLightAndLandscape()
        {
            var scene = EditorSceneManager.OpenScene(Casa1Author.ScenePath);
            var world = GameObject.Find(RootName);
            if (world == null || world.transform.Find("Horizonte del valle") != null)
                throw new InvalidOperationException("Se requiere la primera versión del valle, sin este ajuste.");
            var physics = EnvironmentPhysicsSnapshot.Capture(scene);
            random = new System.Random(99138);
            var flow=Object.FindAnyObjectByType<DemoFlow>();
            view=flow.CameraRig.GetComponent<Camera>(); hero=flow.Director.Hero.transform;
            Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Library}/Materials/{name}.mat");
            soil=M("Valley Soil");stone=M("Weathered Paving");grey=M("Cliff Stone");lime=M("Warm Stone");moss=M("Lichen");
            bark=M("Oak Bark");oak=M("Cured Oak");leaf=M("Oak Foliage");sage=M("Fern");meadow=M("Meadow");wheat=M("Dry Grass");flower=M("Heather Flower");gold=M("Ochre Flower");
            bark.color = new Color(.73f,.56f,.39f); EditorUtility.SetDirty(bark);
            var detail = Map("Ground_Detail.png", false, false);
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(detail));
            importer.wrapMode=TextureWrapMode.Repeat; importer.SaveAndReimport();
            soil.SetTexture("_DetailAlbedoMap", detail);
            soil.SetTextureScale("_DetailAlbedoMap", new Vector2(42,28));
            soil.SetFloat("_DetailAlbedoMapScale",1.23f);
            soil.EnableKeyword("_DETAIL_SCALED"); EditorUtility.SetDirty(soil);
            var outside=Group(world.transform,"Horizonte del valle");
            var horizon = new FrontierArtMesh();
            var backdrop=Tone("Meadow Horizon",Existing("Ground"),new Color(.69f,.70f,.44f));
            GroundStrip(-81,-62,-58,45);GroundStrip(-62,30,-58,-30);GroundStrip(-62,30,30,53);GroundStrip(30,61,-58,53);
            Save(outside,"Laderas exteriores",horizon,false);
            void GroundStrip(int left,int right,int lower,int upper)
            {
                for(var x=left;x<right;x+=2)for(var z=lower;z<upper;z+=2)
                {
                    var a=Edge(x,z);var b=Edge(x,Mathf.Min(z+2,upper));var c=Edge(Mathf.Min(x+2,right),Mathf.Min(z+2,upper));var d=Edge(Mathf.Min(x+2,right),z);
                    horizon.Face(backdrop,a,b,c,d);
                }
            }
            Vector3 Edge(float x,float z)
            {
                var d=Mathf.Max(0,Mathf.Max(Mathf.Max(-62-x,x-30),Mathf.Abs(z)-30));
                var y=GroundY(Mathf.Clamp(x,-62,30),Mathf.Clamp(z,-30,30))-.006f;
                return P(x,y+Mathf.Min(2.5f,d*.24f)*Mathf.PerlinNoise(x*.07f+82,z*.08f+44),z);
            }
            var foreground=new FrontierArtMesh();
            var scatter=new[]{P(-19.6f,0,-5.8f),P(-18.9f,0,-7.8f),P(-19.7f,0,-9.1f),P(-16.8f,0,-12.2f),P(-17.6f,0,-13.0f),P(-11,0,-14.5f),P(-7,0,-13.9f),P(-10.9f,0,-4.4f),P(-17.7f,0,-1.4f),P(-5.2f,0,-5.4f),P(5.1f,0,-10.1f)};
            foreach(var at in scatter)
            {
                var open=NavMesh.SamplePosition(at,out _,.28f,NavMesh.AllAreas);
                for(var i=0;i<8;i++)
                {
                    var p=at+P(R(-.72f,.72f),0,R(-.72f,.72f));p.y=GroundY(p.x,p.z);
                    var size=R(.15f,open?.34f:.57f);
                    Rock(foreground,p,P(size,open?.14f:R(.27f,.64f),size*.78f),i%3==0?lime:grey);
                    Fern(foreground,p+P(.14f,0,.15f),R(.18f,.46f));
                    Tuft(foreground,p+P(-.12f,0,.24f),R(.15f,.32f),7);
                    if(i%3==0)Flowers(foreground,p,R(.19f,.31f),i%2==0?flower:gold);
                }
            }
            Save(outside,"Márgenes del sendero y jardín",foreground);
            var stones = new FrontierArtMesh();
            Cobbles(stones,-3.05f,-.75f,4.6f,3.1f,.39f,.31f);
            // Secondary paving starts just above the compacted mud and meets the foreground apron.
            var paving=Save(outside,"Adoquín de tránsito en la plaza",stones,false);
            paving.transform.localPosition=Vector3.up*.035f;
            var sun=GameObject.Find("Directional Light").GetComponent<Light>();
            sun.transform.rotation=Quaternion.Euler(37,34,0);
            sun.color=new Color(1,.88f,.68f);sun.intensity=1.68f;
            sun.shadowStrength=.90f;
            RenderSettings.sun=sun;
            RenderSettings.ambientSkyColor=new Color(.66f,.70f,.73f);
            RenderSettings.ambientEquatorColor=new Color(.49f,.50f,.43f);
            RenderSettings.ambientGroundColor=new Color(.29f,.26f,.22f);
            foreach(var regional in Object.FindObjectsByType<RegionalAtmosphere>())regional.UseAuthoredOutdoorLighting=true;
            var profile=world.GetComponentInChildren<Volume>().sharedProfile;
            profile.TryGet<ColorAdjustments>(out var colors);colors.contrast.Override(5);colors.postExposure.Override(.34f);colors.saturation.Override(1);
            EditorUtility.SetDirty(colors);
            foreach(var lamp in world.GetComponentsInChildren<Light>().WherePoint())lamp.intensity*=.66f;
            Smoke(outside,P(-15.50f,5.0f,-6.46f),.65f,4f);
            Smoke(outside,P(10.5f,.53f,-12.5f),.45f,3.4f);
            if(physics!=EnvironmentPhysicsSnapshot.Capture(scene))throw new InvalidOperationException("La iluminación cambió colisiones.");
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("No se guardó la iluminación del valle.");
            AssetDatabase.SaveAssets();
            Debug.Log("WORLD_REBUILD: refined outdoor light, ground grain, chimney smoke and perimeter relief.");
        }

        private static void Smoke(Transform root,Vector3 at,float width,float life)
        {
            var materialPath=Library+"/Materials/Smoke.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if(material==null)
            {
                material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                material.SetTexture("_BaseMap",Map("ChimneySmoke.png",false,true));
                material.SetFloat("_Surface",1);material.SetFloat("_ZWrite",0);
                material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetOverrideTag("RenderType","Transparent");material.renderQueue=(int)RenderQueue.Transparent;
                AssetDatabase.CreateAsset(material,materialPath);
            }
            var system=Group(root,"Humo ambiental",at).gameObject.AddComponent<ParticleSystem>();
            var main=system.main;main.duration=6;main.loop=true;main.startLifetime=new ParticleSystem.MinMaxCurve(life*.82f,life);
            main.startSpeed=new ParticleSystem.MinMaxCurve(.33f,.51f);main.startSize=new ParticleSystem.MinMaxCurve(width*.36f,width*.55f);
            main.startColor=new Color(.85f,.82f,.73f,.63f);main.maxParticles=24;main.simulationSpace=ParticleSystemSimulationSpace.World;
            system.transform.rotation=Quaternion.Euler(-78,18,0);
            var emission=system.emission;emission.rateOverTime=5;
            var shape=system.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=10;shape.radius=.087f;
            var size=system.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.48f),new Keyframe(1,2.8f)));
            var fade=system.colorOverLifetime;fade.enabled=true;
            var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.85f,.20f),new GradientAlphaKey(0,1)});
            fade.color=new ParticleSystem.MinMaxGradient(gradient);
            var renderer=system.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;
        }
    }

    internal static class WorldRebuildLightFilter
    {
        internal static System.Collections.Generic.IEnumerable<Light> WherePoint(this Light[] lights)
        { foreach(var light in lights) if(light.type==LightType.Point) yield return light; }
    }
}
