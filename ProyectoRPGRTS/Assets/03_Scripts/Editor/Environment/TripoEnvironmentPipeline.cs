using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

namespace Aethernia.Editor.Environment
{
    public enum TripoFootprint { VisualOnly, Building, Trunk }

    public static class TripoEnvironmentPipeline
    {
        public const string Root="Assets/LocalOnly/TripoEnvironment";

        public static GameObject CopyFbx(string original,string id)
        {
            if(!File.Exists(original)||!string.Equals(Path.GetExtension(original),".fbx",StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Selecciona un FBX original. Para GLB, usa un importador ya disponible o exporta FBX.");
            if(!ValidId(id))throw new ArgumentException("Usa el identificador de la lista, por ejemplo A01.");
            var folder=Root+"/"+id+"/Source";
            EnvironmentMaterials.Folder(folder);
            var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/"+Path.GetFileName(original));
            File.Copy(original,path,false);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            if(AssetImporter.GetAtPath(path) is ModelImporter importer)
            {
                importer.importAnimation=false;
                importer.importCameras=false;
                importer.importLights=false;
                importer.addCollider=false;
                importer.isReadable=false;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        public static Material CreateMaterial(string id,Texture2D albedo,Texture2D normal,Texture2D mask,float smoothness)
        {
            if(!ValidId(id)||albedo==null)throw new ArgumentException("Indica el ID y el mapa de color.");
            if(normal!=null&&(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(normal)) as TextureImporter)?.textureType!=TextureImporterType.NormalMap)
                throw new ArgumentException("Marca la copia del normal como Normal map antes de preparar el material.");
            if(mask!=null&&(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(mask)) as TextureImporter)?.sRGBTexture!=false)
                throw new ArgumentException("La máscara metálica debe importarse en espacio lineal, con suavidad en alfa.");
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null)throw new InvalidOperationException("No se encontró URP/Lit.");
            var material=new Material(shader){name=id+" · Tripo URP",enableInstancing=true};
            material.SetTexture("_BaseMap",albedo);
            material.SetFloat("_Smoothness",Mathf.Clamp01(smoothness));
            if(normal!=null){material.SetTexture("_BumpMap",normal);material.EnableKeyword("_NORMALMAP");}
            if(mask!=null)
            {
                material.SetTexture("_MetallicGlossMap",mask);
                material.SetFloat("_Metallic",1);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            var folder=Root+"/"+id;
            EnvironmentMaterials.Folder(folder);
            AssetDatabase.CreateAsset(material,AssetDatabase.GenerateUniqueAssetPath(folder+"/"+id+"_URP.mat"));
            return material;
        }

        public static GameObject SavePrefab(string id,GameObject high,GameObject low,Material material,
            float height,float yaw,TripoFootprint footprint,Vector2 collisionSize)
        {
            if(!ValidId(id))throw new ArgumentException("Identificador inválido.");
            if(high==null||!AssetDatabase.Contains(high)||(low!=null&&!AssetDatabase.Contains(low)))
                throw new ArgumentException("Selecciona modelos importados desde Project.");
            var root=Build(high,low,material,height,yaw,footprint,collisionSize,id);
            try
            {
                var folder=Root+"/"+id;
                EnvironmentMaterials.Folder(folder);
                var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/"+id+".prefab");
                return PrefabUtility.SaveAsPrefabAsset(root,path)??throw new InvalidOperationException("No se pudo guardar el prefab.");
            }
            finally{Object.DestroyImmediate(root);}
        }

        // The stage is independent of the scene and imported meshes remain linked to their source.
        public static GameObject Build(GameObject high,GameObject low,Material material,float height,float yaw,
            TripoFootprint footprint,Vector2 collisionSize,string label)
        {
            if(high==null||high==low||!float.IsFinite(height)||height<=.01f||!float.IsFinite(yaw))
                throw new ArgumentException("Indica un modelo, altura positiva y un LOD distinto.");
            if(material!=null&&!IsUrp(material))throw new ArgumentException("Selecciona un material URP.");
            if(footprint!=TripoFootprint.VisualOnly&&
                (!float.IsFinite(collisionSize.x)||!float.IsFinite(collisionSize.y)||collisionSize.x<=0||collisionSize.y<=0))
                throw new ArgumentException("Indica una huella positiva en metros.");
            var root=new GameObject(label);
            try
            {
                var visual=new GameObject("Pivote visual").transform;
                visual.SetParent(root.transform,false);
                visual.localRotation=Quaternion.Euler(0,yaw,0);
                var primary=InstantiateVisual(high,visual,material);
                var bounds=Measure(primary);
                if(bounds.size.y<=.001f)throw new InvalidOperationException("La malla no tiene altura medible.");
                visual.localScale=Vector3.one*(height/bounds.size.y);
                bounds=Measure(primary);
                visual.localPosition=-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                if(low!=null)
                {
                    var reduced=InstantiateVisual(low,visual,material);
                    var lod0=primary.GetComponentsInChildren<Renderer>();
                    var lod1=reduced.GetComponentsInChildren<Renderer>();
                    var lowBounds=Measure(reduced);
                    if(Mathf.Abs(lowBounds.min.y)>.15f*height||Mathf.Abs(lowBounds.size.y-height)>.18f*height||
                        Vector2.Distance(new Vector2(lowBounds.center.x,lowBounds.center.z),Vector2.zero)>.22f*height)
                        throw new ArgumentException("El LOD debe compartir escala y pivote con el original.");
                    if(Triangles(reduced)>=Triangles(primary))
                        throw new ArgumentException("El LOD debe reducir geometría.");
                    var group=root.AddComponent<LODGroup>();
                    group.SetLODs(new[]{new LOD(.34f,lod0),new LOD(.075f,lod1)});
                    group.RecalculateBounds();
                }
                if(footprint!=TripoFootprint.VisualOnly)AddFootprint(root,footprint,height,collisionSize);
                return root;
            }
            catch{Object.DestroyImmediate(root);throw;}
        }

        private static bool ValidId(string id)=>id!=null&&id.Length==3&&"ANP".Contains(id[0])&&id[1]>='0'&&id[1]<='9'&&id[2]>='0'&&id[2]<='9';
        private static bool IsUrp(Material material)=>material!=null&&material.shader!=null&&material.shader.name.StartsWith("Universal Render Pipeline/",StringComparison.Ordinal);

        private static GameObject InstantiateVisual(GameObject source,Transform parent,Material material)
        {
            var node=(PrefabUtility.IsPartOfPrefabAsset(source)
                ? (GameObject)PrefabUtility.InstantiatePrefab(source,parent) : Object.Instantiate(source,parent,false));
            foreach(var item in node.GetComponentsInChildren<Collider>(true))item.enabled=false;
            foreach(var item in node.GetComponentsInChildren<NavMeshObstacle>(true))item.enabled=false;
            foreach(var item in node.GetComponentsInChildren<LODGroup>(true))item.enabled=false;
            foreach(var renderer in node.GetComponentsInChildren<MeshRenderer>())
            {
                if(material!=null)
                    renderer.sharedMaterials=Enumerable.Repeat(material,Mathf.Max(1,renderer.sharedMaterials.Length)).ToArray();
                if(renderer.sharedMaterials.Length==0||renderer.sharedMaterials.Any(m=>!IsUrp(m)))
                    throw new ArgumentException("El modelo tiene materiales incompatibles. Asigna un URP/Lit o prepara sus ranuras.");
            }
            return node;
        }

        private static Bounds Measure(GameObject node)
        {
            var renderers=node.GetComponentsInChildren<MeshRenderer>();
            if(renderers.Length==0)throw new ArgumentException("El entorno requiere mallas estáticas.");
            var bounds=renderers[0].bounds;
            foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        private static long Triangles(GameObject node)
        {
            long result=0;
            foreach(var filter in node.GetComponentsInChildren<MeshFilter>())
            {
                var mesh=filter.sharedMesh;
                if(mesh==null)continue;
                for(var i=0;i<mesh.subMeshCount;i++)
                    if(mesh.GetTopology(i)==MeshTopology.Triangles)result+=mesh.GetIndexCount(i)/3;
            }
            return result;
        }

        private static void AddFootprint(GameObject root,TripoFootprint footprint,float height,Vector2 size)
        {
            var obstacle=root.AddComponent<NavMeshObstacle>();
            obstacle.carving=true;
            if(footprint==TripoFootprint.Building)
            {
                var collider=root.AddComponent<BoxCollider>();
                collider.center=Vector3.up*(height*.5f);
                collider.size=new Vector3(size.x,height,size.y);
                obstacle.shape=NavMeshObstacleShape.Box;
                obstacle.center=collider.center;
                obstacle.size=collider.size;
            }
            else
            {
                var collider=root.AddComponent<CapsuleCollider>();
                collider.radius=Mathf.Max(size.x,size.y)*.5f;
                collider.height=Mathf.Max(collider.radius*2,Mathf.Min(2,height));
                collider.center=Vector3.up*(collider.height*.5f);
                obstacle.shape=NavMeshObstacleShape.Capsule;
                obstacle.center=collider.center;
                obstacle.radius=collider.radius;
                obstacle.height=collider.height;
            }
        }
    }
}
