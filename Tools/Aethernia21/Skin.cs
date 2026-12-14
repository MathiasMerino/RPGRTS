using System;using System.IO;using UnityEngine;using UnityEditor;
public static class A21Skin{
 public static object Run(){
 const string path="Assets/Art/UI/Aethernia21/Resources/Aethernia21/WoodBronzePanel.png";
 if(File.Exists(path))return "Skin already exists";
 var t=new Texture2D(128,128,TextureFormat.RGBA32,false);
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){
 var edge=Math.Min(Math.Min(x,127-x),Math.Min(y,127-y));
 float grain=Mathf.PerlinNoise(x*.065f,y*.7f)*.025f+Mathf.Sin(y*.9f+Mathf.PerlinNoise(x*.05f,y*.05f)*2)*.005f;
 var c=new Color(.105f+grain,.080f+grain*.78f,.054f+grain*.55f,1);
 if(edge<2)c=new Color(.025f,.021f,.017f,1);
 else if(edge<4)c=new Color(.48f,.34f,.16f,1);
 else if(edge<6)c=new Color(.14f,.10f,.05f,1);
 else if(edge==8)c=new Color(.30f,.22f,.11f,1);
 var corner=(x<14||x>113)&&(y<14||y>113);if(corner&&edge>=4&&edge<8)c=new Color(.54f,.40f,.20f,1);
 t.SetPixel(x,y,c);
 }t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path);
 var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spriteBorder=new Vector4(14,14,14,14);imp.mipmapEnabled=false;imp.filterMode=FilterMode.Bilinear;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.maxTextureSize=128;imp.SaveAndReimport();return "128px original shared wood/bronze 9-slice";
 }
}