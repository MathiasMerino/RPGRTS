using System;
using UnityEditor;
using UnityEngine.Rendering.Universal;
public static class FinishArtQuality{
public static object Run(){if(UnityEngine.Application.dataPath.Replace('\\','/')!="C:/Users/Mathy/Desktop/PROYECTO GAME/ProyectoRPGRTS/Assets")throw new Exception("Wrong project");var asset=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/13_AlphaCandidate/Graphics/Alto.asset");var old=asset.shadowDistance;asset.shadowDistance=90;EditorUtility.SetDirty(asset);AssetDatabase.SaveAssets();return new{before=old,after=asset.shadowDistance};}}
