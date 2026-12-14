using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using Aethernia;
public static class MasterV8Offhand{
 public static object Run(){if(Application.isPlaying)throw new Exception("Edit only");var cat=AssetDatabase.LoadAssetAtPath<CharacterVisualCatalog>("Assets/LocalOnly/Tripo/PresentationFix27/ClassVisualsClean.asset");var rows=new List<object>();
 foreach(var race in new[]{"human","elf","dwarf","orc"}){var p=cat.Find("warrior",race);var path=AssetDatabase.GetAssetPath(p);var root=PrefabUtility.LoadPrefabContents(path);int changed=0;var views=new HashSet<GameObject>();var duplicates=new List<int>();try{var model=root.GetComponent<CharacterVisualModel>();var so=new SerializedObject(model);var list=so.FindProperty("bindings");
 for(int i=0;i<list.arraySize;i++){var row=list.GetArrayElementAtIndex(i);var v=row.FindPropertyRelative("Visual").objectReferenceValue as GameObject;if(v==null)continue;bool shield=row.FindPropertyRelative("Slot").enumValueIndex==(int)VisualEquipmentSlot.Accessory&&v.name.IndexOf("shield",StringComparison.OrdinalIgnoreCase)>=0;
 if(shield){if(!views.Add(v)){duplicates.Add(i);continue;}row.FindPropertyRelative("Source").enumValueIndex=(int)EquipmentStateSource.Offhand;row.FindPropertyRelative("ItemId").stringValue="frontier-shield";changed++;}}
 foreach(var i in duplicates.OrderByDescending(i=>i))list.DeleteArrayElementAtIndex(i);
 if(changed!=1)throw new Exception(race+" expected one shield binding, got "+changed);so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.SaveAsPrefabAsset(root,path);rows.Add(new{race,shieldBindings=changed,source="Offhand"});
 }finally{PrefabUtility.UnloadPrefabContents(root);}}
 AssetDatabase.SaveAssets();return rows;
 }}