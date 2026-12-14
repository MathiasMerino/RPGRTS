from pathlib import Path
import re
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME').resolve()
assert Path.cwd().resolve()==root
source=(root/'Tools/Refinement111/CompanionCombatQA.cs').read_text(encoding='utf-8-sig')
source=source.replace('R111CompanionCombatQA','R111StandaloneChecks')
source=source.replace('static DemoFlow f;', 'public static string Root;static string P(string name)=>Path.Combine(Root,name);static DemoFlow f;')
source=re.sub(r'"Logs/Refinement111/([^"\r\n]*)"',lambda m:'P("'+m.group(1)+'")',source)
# Concatenated timestamp/shot paths need the complete filename inside P(), never beside the directory.
source=source.replace('P("companion-combat-failure-")+DateTime.UtcNow.ToString("HHmmss")+".json"','P("companion-combat-failure-"+DateTime.UtcNow.ToString("HHmmss")+".json")')
source=source.replace('"Logs/Refinement111/"+name+".png"','P(name+".png")')
source=source.replace('P("")+name+".png"','P(name+".png")')
source=source.replace('await Shot("companion-guard")','await Task.Delay(220);await Shot("companion-guard")')
source+='\n'+(root/'Tools/Refinement111/PlayerLauncher.cs').read_text(encoding='utf-8-sig')
output=root/'Tools/Refinement111/Refinement111PlayerSmoke.cs'
output.write_text(source,encoding='utf-8')
print('Prepared explicit-argument standalone tests outside Assets; no imports triggered.')
