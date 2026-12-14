from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/GuidedIntroduction.cs';s=p.read_text(encoding='utf-8')
s=s.replace('else if(step==2)\n            {','else if(step==2)\n            {\n                resourcePending=false;')
s=s.replace('item.Kind==WorldInteractionKind.Materials||item.Kind==WorldInteractionKind.Store','item.Kind==WorldInteractionKind.Materials||item.Kind==WorldInteractionKind.Door')
s=s.replace('            var hud=flow.ExistingHud.CompactView;','            resourceWood=observed.Wood;resourceFood=observed.Food;\n            var hud=flow.ExistingHud.CompactView;')
p.write_text(s,encoding='utf-8')
