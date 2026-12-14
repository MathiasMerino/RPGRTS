using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using Aethernia;using Object=UnityEngine.Object;
public static class A21Thumbnails{
 static void Folder(string p){if(AssetDatabase.IsValidFolder(p))return;var i=p.LastIndexOf('/');Folder(p.Substring(0,i));AssetDatabase.CreateFolder(p.Substring(0,i),p.Substring(i+1));}
 public static async Task<object> Run(){
 if(Application.isPlaying)throw new Exception("Edit only");var c=Object.FindAnyObjectByType<WorldConstruction>();var dir="Assets/Art/UI/Aethernia21/Resources/Aethernia21/BuildingCards";Folder(dir);int count=0;
 foreach(var b in c.VisualBindings.Concat(new[]{new BuildingPrefabBinding{Id="palisade",Prefab=KingdomVisualLibrary.Shared?.Palisade}}).Where(b=>b.Prefab!=null).GroupBy(b=>b.Id).Select(g=>g.First())){
 var target=dir+"/"+b.Id+".png";if(File.Exists(target)){count++;continue;}
 Texture2D image=null;var end=Time.realtimeSinceStartup+15;while(image==null&&Time.realtimeSinceStartup<end){image=AssetPreview.GetAssetPreview(b.Prefab);if(image==null)await Task.Delay(150);}
 if(image==null)image=AssetPreview.GetMiniThumbnail(b.Prefab);if(image==null)throw new Exception("No preview "+b.Id);
 var rt=RenderTexture.GetTemporary(image.width,image.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var previous=RenderTexture.active;Graphics.Blit(image,rt);RenderTexture.active=rt;var copy=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);copy.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);copy.Apply();RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);
 File.WriteAllBytes(target,copy.EncodeToPNG());Object.DestroyImmediate(copy);AssetDatabase.ImportAsset(target);
 var imp=(TextureImporter)AssetImporter.GetAtPath(target);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.maxTextureSize=256;imp.textureCompression=TextureImporterCompression.Compressed;imp.SaveAndReimport();count++;
 }return "Existing building prefab thumbnails: "+count;
 }
}