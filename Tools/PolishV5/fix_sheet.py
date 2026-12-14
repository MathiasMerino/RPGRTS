from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/ProgressionPanelView.cs');s=p.read_text(encoding='utf8').replace('438,64,190,44','438,64,190,52').replace('640,64,190,44','640,64,190,52').replace('438,126,392,186','438,136,392,186')
s=s.replace('foreach(var text in new[]{stats,technique,equipment,choices})','foreach(var button in new[]{impact,discipline}){var label=button.GetComponentInChildren<TMP_Text>();label.fontSize=16;label.enableAutoSizing=true;label.fontSizeMin=14;label.fontSizeMax=16;}\n                foreach(var text in new[]{stats,technique,equipment,choices})')
needle='button.GetComponentInChildren<TMP_Text>().text=title+" "+rank+"/"+maximum+" · "+(rank>=maximum?"COMPLETA":"1 punto · Nv"+(2+rank));'
assert needle in s;s=s.replace(needle,'button.GetComponentInChildren<TMP_Text>().text=title+" "+rank+"/"+maximum+(cleanSheet?"\\n":" · ")+(rank>=maximum?"COMPLETA":"1 punto · Nv"+(2+rank));');p.write_text(s,encoding='utf8')
