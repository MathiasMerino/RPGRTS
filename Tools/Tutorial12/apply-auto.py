from pathlib import Path
import subprocess
root=Path.cwd();base=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
changes={}
def edit(p,a,b):
 p=base/p;s=changes.get(p,p.read_text(encoding='utf-8-sig'))
 if a not in s: raise Exception(f'Missing anchor {p}: {a[:90]}')
 changes[p]=s.replace(a,b)
edit('Demo/UxExperienceView.cs','if(label.GetComponentInParent<Canvas>()==null)label.gameObject.SetActive(false);','if(label.GetComponentInParent<Canvas>()==null&&label.GetComponentInParent<CombatDiceView>()==null)label.gameObject.SetActive(false);')
edit('Tutorial12/CombatDiceView.cs','text.GetComponent<MeshRenderer>().shadowCastingMode','text.ForceMeshUpdate();text.GetComponent<MeshRenderer>().shadowCastingMode')
edit('Construction/SettlementOperations.cs','ProductionPaused = blueprint.FoodPerCycle > 0 || blueprint.WoodPerCycle > 0 || blueprint.GoldPerCycle>0','ProductionPaused = !ProductionAutomation.Enabled(state) && (blueprint.FoodPerCycle > 0 || blueprint.WoodPerCycle > 0 || blueprint.GoldPerCycle>0)')
edit('Construction/SettlementOperations.cs','if(building==null||!state.Buildings.Contains(building))return false;var profile=rules.Find(building.Id);','if(ProductionAutomation.Enabled(state))return false; // Production follows real workers, inputs and capacity.\n            if(building==null||!state.Buildings.Contains(building))return false;var profile=rules.Find(building.Id);')
# Consumers share one compatibility policy. Historical auxiliary campaigns keep their manual rules.
for p,state in [('Construction/SettlementOperations.cs','state'),('Kingdom/KingdomOperations.cs','s'),('Kingdom/KingdomResidents.cs','s'),('Kingdom/KingdomEvolutionOps.cs','s'),('WorldExpansion03/CampaignKingdomOperations.cs','s')]:
 path=base/p;s=changes.get(path,path.read_text(encoding='utf-8-sig'))
 s=s.replace('building.ProductionPaused||','ProductionAutomation.Paused(state,building)||')
 s=s.replace('s.Buildings[r.Building].ProductionPaused','ProductionAutomation.Paused(s,s.Buildings[r.Building])')
 s=s.replace('b.ProductionPaused||',f'ProductionAutomation.Paused({state},b)||')
 s=s.replace('||b.ProductionPaused)',f'||ProductionAutomation.Paused({state},b))')
 changes[path]=s
edit('Kingdom/KingdomOperations.cs','s.Demo.Produced>=r.Foundation.PromotionProduced','(ProductionAutomation.Enabled(s)?ProductionAutomation.Organized(s):s.Demo.Produced>=r.Foundation.PromotionProduced)')
edit('Chapter01/Chapter01CampActors.cs','!b.ProductionPaused','!ProductionAutomation.Paused(s,b)') # check variable below
edit('Demo/DemoFlow.cs','Session.SettlementTravel?.PrepareState(state);','if(GetComponent<Chapter01Flow>()!=null)ProductionAutomation.Enable(state);\n            Session.SettlementTravel?.PrepareState(state);')
edit('Demo/DemoFlow.cs','PrototypeSaveStore.Load(chosen, Session.Rules, out var saved)','PrototypeSaveStore.Load(chosen, Session.Rules, out var saved, Session.Chapter01!=null)')
edit('World/PrototypeDirector.cs','PrototypeSaveStore.Load(path, session.Rules, out var loaded)','PrototypeSaveStore.Load(path, session.Rules, out var loaded, session.Chapter01!=null)')
edit('Persistence/PrototypeSaveStore.cs','public static bool Load(string path, PrototypeRules rules, out PrototypeState state)','public static string LastMigrationBackup { get; private set; } = "";\n        public static bool Load(string path, PrototypeRules rules, out PrototypeState state, bool automaticProduction=false)')
edit('Persistence/PrototypeSaveStore.cs','state = candidate; return true;','''// Read-only save menus never migrate. A real MAIN load must secure the exact source first.
                if(automaticProduction&&!ProductionAutomation.Enabled(candidate))
                {
                    var folder=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)),"Backups","BeforeV12");
                    Directory.CreateDirectory(folder);
                    var backup=Path.Combine(folder,Path.GetFileName(path)+"."+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfffffff")+".bak");
                    File.Copy(path,backup,false);LastMigrationBackup=backup;
                    ProductionAutomation.Enable(candidate);
                }
                state = candidate; return true;''')
edit('Chapter01/Chapter01Flow.cs','case "ch01:cycle" when State.Demo.Produced > 0:','case "ch01:cycle" when ProductionAutomation.Enabled(State)?ProductionAutomation.Organized(State):State.Demo.Produced > 0:')
edit('Chapter01/Chapter01Log.cs','Activa la instalación y espera un ciclo.','Asigna un trabajador a la Granja o Taller y consulta su producción automática.')
edit('Chapter01/Chapter01Flow.cs','Actívalo y espera el primer ciclo.','Selecciona la Granja o Taller y asigna un trabajador. Producirá automáticamente si tiene insumos y espacio; puedes seguir explorando.')
edit('CampaignMasterV8/MasterCampaignRules.cs','(s.Demo?.Produced??0)>=ProductionTarget(s)','(ProductionAutomation.Enabled(s)?ProductionAutomation.Organized(s):(s.Demo?.Produced??0)>=ProductionTarget(s))')
edit('CampaignMasterV8/MasterCampaignRules.cs','if(!Has(s,Prepared))return $"SUMINISTROS PARA LA DEFENSA','if(!Has(s,Prepared)&&ProductionAutomation.Enabled(s))return "SUMINISTROS PARA LA DEFENSA\\nOrganiza una Granja o Taller con trabajadores; asigna tres guardias y entrega 5 madera y 3 alimento al enlace. No necesitas esperar entregas adicionales.";\n            if(!Has(s,Prepared))return $"SUMINISTROS PARA LA DEFENSA')
# UI hides the old manual switches rather than adding another economy controller.
edit('Demo/DemoSettlementPanel.cs','activate.interactable=b!=null','activate.gameObject.SetActive(!ProductionAutomation.Enabled(state));\n            activate.interactable=b!=null')
edit('Demo/DemoSettlementPanel.cs','(b.ProductionPaused?" · producción pausada":" · activo")','(" · "+ProductionAutomation.Status(state,b,Rules))')
edit('Kingdom/KingdomPanel.Management08.cs','productionAction.gameObject.SetActive(b?.Id is "farm" or "workshop");','productionAction.gameObject.SetActive(!ProductionAutomation.Enabled(State)&&(b?.Id is "farm" or "workshop"));')
edit('Kingdom/KingdomPanel.Management08.cs','{(b.ProductionPaused?"pausado":"operativo")}','{ProductionAutomation.Status(State,b,Rules)}')
edit('Kingdom/KingdomPanel.Contextual.cs','(b.ProductionPaused?"Producción pausada":"Operativo")','ProductionAutomation.Status(State,b,Rules)')
edit('Kingdom/KingdomPanel.Contextual.cs','ContextAction(0,"production",','if(!ProductionAutomation.Enabled(State))ContextAction(0,"production",')
edit('Kingdom/KingdomPanel.Contextual.cs','&&!b.ProductionPaused','&&!ProductionAutomation.Paused(State,b)')
edit('Kingdom/KingdomPanel.cs','&&!b.ProductionPaused','&&!ProductionAutomation.Paused(State,b)')
edit('Kingdom/KingdomPanel.cs','{(b.ProductionPaused?"pausado":"operativo")}','{ProductionAutomation.Status(State,b,Rules)}')
# Shared human-readable prerequisite replaces mandatory delivery counts only in the active MAIN economy.
for p in ['Kingdom/KingdomPanel.cs','Kingdom/KingdomPanel.Management08.cs','Kingdom/KingdomPanel.Contextual.cs']:
 path=base/p;s=changes[path]
 s=s.replace('{cfg.PromotionProduced} recursos entregados.','{ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)}.')
 s=s.replace('{cfg.PromotionProduced} recursos producidos.','{ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)}.')
 s=s.replace('"+cfg.PromotionProduced+" recursos entregados.','"+ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)+".')
 s=s.replace('cfg.PromotionProduced+" recursos entregados · "','ProductionAutomation.PromotionRequirement(State,cfg.PromotionProduced)+" · "')
 changes[path]=s
# backup exact targets before overwrite, with .meta, in the configured tool.
subprocess.run(['python','Tools/aeth-local.py','backup',*[str(p.relative_to(root)) for p in changes]],check=True)
for p,s in changes.items():p.write_text(s,encoding='utf-8')
print('Updated',len(changes),'scoped source files')
