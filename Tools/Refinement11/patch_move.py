exec((__import__("pathlib").Path("Tools/Refinement11/patch_camp_grid.py").read_text()).split('patch(Path("World/')[0])
patch(Path("UI/CoreTacticalHud.cs"),'flow.Director.Encounter.ClearCoreTarget();','flow.Director.Encounter.CancelMovementSelection();flow.Director.Encounter.ClearCoreTarget();')
patch(Path("UI/CoreTacticalHud.cs"),'if(id=="attack"&&','if(flow.Front.Refinement11){if(id=="approach"){aimTechnique=aimAttack=false;flow.Director.Encounter.EnableGrid();Render();return;}flow.Director.Encounter.CancelMovementSelection();}\n            if(id=="attack"&&')
patch(Path("UI/CoreTacticalHud.cs"),'actions[3].interactable=ready&&movement>.05f&&encounter.HasCoreTarget;','actions[3].interactable=ready&&movement>.05f&&(flow.Front.Refinement11||encounter.HasCoreTarget);if(flow.Front.Refinement11){actions[3].GetComponentInChildren<TMP_Text>().text="Mover";gridButton.gameObject.SetActive(false);}')
patch(Path("UI/CoreTacticalHud.cs"),'else techniqueLabel.text=skill?.TechniqueUnlocked==true?"Técnica "+encounter.TechniqueFocus:"Técnica Nv2";','else techniqueLabel.text=skill?.TechniqueUnlocked==true?(flow.Front.Refinement11?skill.TechniqueTitle:"Técnica "+encounter.TechniqueFocus):"Técnica Nv2";')
patch(Path("UI/TacticalGridView.cs"),'var ready=encounter.TacticalPreviewEnabled;','var selecting=WorldV10.Instance==null||encounter.GridEnabled;\n            var ready=encounter.TacticalPreviewEnabled;')
patch(Path("UI/TacticalGridView.cs"),'if(ready&&Mouse.current!=null','if(ready&&selecting&&Mouse.current!=null')
patch(Path("UI/TacticalGridView.cs"),'instruction.text=message;','instruction.text=selecting?message:"";')
patch(Path("UI/CoreTacticalHud.cs"),'Acercarse · usa movimiento','Mover · usa movimiento')
patch(Path("Exploration/PlayerCommands.cs"),'if (session.Mode != PrototypeMode.Exploration) return session.RouteWorldClick(hit.point, hit.collider, primary);','''if(session.Mode==PrototypeMode.TurnCombat&&WorldV10.Instance!=null)
            {
                var encounter=WorldV10.Instance.Flow.Director.Encounter;
                if(encounter.GridEnabled)return encounter.Move(hit.point);
                if(!primary)return false;
            }
            if (session.Mode != PrototypeMode.Exploration) return session.RouteWorldClick(hit.point, hit.collider, primary);''')
print("Tactical selection patched")
