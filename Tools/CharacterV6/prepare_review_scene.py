from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/AuthorQualityScene.cs').read_text(encoding='utf-8').replace('ORC_Warrior_Optimized_Apose','ORC_Warrior_Optimized_MaterialReview').replace('ORC_Warrior_Equipped_Candidate','ORC_Warrior_Equipped_Forward_Candidate').replace('cam.orthographicSize=2.5f','cam.orthographicSize=2.0f')
s=s.replace('go.transform.position=new Vector3((i-1)*2.1f,0,0);','go.transform.position=new Vector3((i-1)*2.1f,0,0);if(i<2)go.transform.Rotate(0,180,0,Space.World);')
s=s.replace('EditorSceneManager.SaveScene(scene,ScenePath);','EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SetLabels(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath),new[]{"CHARACTER_V6","STAGING_ONLY","QUALITY_REVIEW"});')
(root/'Tools/CharacterV6/AuthorQualitySceneFinal.cs').write_text(s.replace('class CharacterV6AuthorQualityScene','class CharacterV6AuthorQualitySceneFinal'),encoding='utf-8')
