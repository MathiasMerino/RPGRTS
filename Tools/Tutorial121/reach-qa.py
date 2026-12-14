from pathlib import Path
p=Path('Tools/Tutorial121/ModalDiceQA.cs');s=p.read_text(encoding='utf-8-sig').replace('try{await Tutorial12EntryChecks.Run();f=Object.FindAnyObjectByType<DemoFlow>();', 'try{f=Object.FindAnyObjectByType<DemoFlow>();if(f.Session.Mode!=PrototypeMode.TurnCombat||!f.SlotPath.Contains("Tutorial121"))await Tutorial12EntryChecks.Run();f=Object.FindAnyObjectByType<DemoFlow>();')
s=s.replace('e.TrySelect(e.Enemy.GetComponentInChildren<Collider>());e.Attack();', 'e.TrySelect(e.Enemy.GetComponentInChildren<Collider>());if(e.CoreTargetStatus(false)!=null){e.CancelMovementSelection();e.Approach();await W(()=>!f.Director.Hero.IsMoving&&!e.GridMoving);}if(e.CoreTargetStatus(false)==null)e.Attack();else e.Guard();')
p.write_text(s,encoding='utf-8')
p=Path('Tools/Tutorial121/EditorQA.cs');s=p.read_text(encoding='utf-8-sig')
old='if(Vector3.Distance(f.Director.Hero.transform.position,e.EnemyPosition)>f.Session.HeroProfile.Range){e.Approach();await W(()=>!f.Director.Hero.IsMoving);}'
new='await Reach(e);'
assert old in s;s=s.replace(old,new)
insert='''static async Task Reach(TurnEncounter e){for(int n=0;n<4&&e.CoreTargetStatus(false)!=null;n++){e.CancelMovementSelection();e.Approach();await W(()=>!f.Director.Hero.IsMoving&&!e.GridMoving);if(e.CoreTargetStatus(false)==null)break;if(e.GridActionAvailable)e.Guard();C(e.RequestEndTurn(),"native end turn when approach budget is exhausted");await W(()=>e.Battle!=null&&e.Battle.Phase==TurnPhase.Player&&e.CanUseCoreCommands);}C(e.CoreTargetStatus(false)==null,"actual native attack range and clear line reached without enlarging range");}\n'''
s=s.replace('public static async Task<object> Run()',insert+'public static async Task<object> Run()');p.write_text(s,encoding='utf-8')
