from pathlib import Path
import re
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve();assert Path.cwd().resolve()==root
folder=root/'Tools/Refinement112';out=folder/'Staging';out.mkdir(exist_ok=True)
parts=[];usings=[]
for name in ['ClueRoute','UiQA','WallsQA']:
    source=(folder/(name+'.cs')).read_text(encoding='utf-8-sig')
    header,body=source.split('public static class ',1)
    for item in header.split(';'):
        if item.strip() and item.strip() not in usings:usings.append(item.strip())
    body='public static class '+body
    if name=='ClueRoute':
        before='Check(f.Session.SettlementTravel.BeginTravel(false),"native leave base for next chapter");'
        body=body.replace(before,'state=f.Session.State;if(state.Items.Sum(i=>i.Count)>=8){Check(f.GetComponent<DemoSettlementPanel>().SellItem("forge-ore"),"native spare ore sale frees message space");}'+before)
        # Avoid a stale wave boundary racing the HUD update when selecting native movement.
        body=body.replace('e.GroupApproach();','e.Approach();')
    body=body.replace('"Logs/Refinement112/"+name+".png"','R112ValidationPaths.File(name+".png")').replace('"Logs/Refinement112/"+n+".png"','R112ValidationPaths.File(n+".png")')
    body=re.sub(r'"Logs/Refinement112/([^"\r\n]*)"',lambda m:'R112ValidationPaths.File("'+m.group(1)+'")',body)
    for prefix in ['clue-route-failure-','ui-failure-','walls-failure-']:
        body=body.replace('R112ValidationPaths.File("'+prefix+'")+DateTime.UtcNow.ToString("HHmmss")+".json"','R112ValidationPaths.File("'+prefix+'"+DateTime.UtcNow.ToString("HHmmss")+".json")')
    body=body.replace('"Logs/Refinement111/advanced-gameplay.json"','R112ValidationPaths.File("advanced-gameplay.json")')
    if name=='ClueRoute':body=body.replace('checks.Clear();try','checks.Clear();f.GetComponent<KingdomPanel>().Close();f.GetComponent<WorldExploration>().Close();f.ExistingHud.ClosePanels();try')
    body=body.replace('R112ValidationPaths.File("")+name+".json"','R112ValidationPaths.File(name+".json")')
    parts.append(body)
source=';\n'.join(usings)+';\npublic static class R112ValidationPaths{public static string Root;public static string File(string name)=>Path.Combine(Root,name);}\n'+'\n'.join(parts)
(out/'Refinement112Checks.cs').write_text(source,encoding='utf-8')
print('Prepared shared Editor/Windows QA source outside Assets; not installed or executed yet.')

