from pathlib import Path
root=Path(r'C:/Users/Mathy/Desktop/PROYECTO GAME').resolve()
if Path.cwd().resolve()!=root:raise SystemExit('Wrong workspace')
s=(root/'Tools/CharacterV6/ReviewSceneQA.cs').read_text(encoding='utf-8').replace('class CharacterV6ReviewSceneQA','class CharacterV6ReviewSceneQAFinal').replace('ORC_review_play_','ORC_review_final_').replace('review-play-result.json','review-final-play-result.json')
s=s.replace('Check(d.CanAnimate&&a.enabled&&a.isInitialized,"real preview Animator");','Check(d.CanAnimate&&a.enabled&&a.isInitialized,"real preview Animator");var labels=Object.FindObjectsByType<TMPro.TextMeshPro>();Check(labels.Select(t=>t.transform.position.x).Distinct().Count()==3,"separated world labels");Check(labels.All(t=>t.transform.position.y>2.2f),"labels above models");')
(root/'Tools/CharacterV6/ReviewSceneQAFinal.cs').write_text(s,encoding='utf-8')
p=root/'Tools/CharacterV6/InspectReviewLabels.cs';p.write_text(p.read_text(encoding='utf-8').replace('Object.FindObjectsByType<TextMeshPro>(FindObjectsSortMode.None)','Object.FindObjectsByType<TextMeshPro>()'),encoding='utf-8')
