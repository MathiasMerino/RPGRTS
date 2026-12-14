from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert Path.cwd()==root
runtime=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
# Decode the known mixed file without damaging valid UTF-8 strings.
p=runtime/'UI/CoreTacticalHud.cs'
raw=p.read_bytes()
s=raw.decode('utf-8','surrogateescape')
s=''.join(bytes([ord(c)-0xdc00]).decode('cp1252') if 0xdc80<=ord(c)<=0xdcff else c for c in s)
old='gridView=DemoWidgets.Stretch(parent,"Casillas de movimiento")'
insert='foreach(var b in new[]{gridButton,disengageButton}){var t=b.GetComponentInChildren<TMP_Text>();t.enableAutoSizing=true;t.fontSizeMin=13;t.fontSizeMax=16;}\n                '
assert old in s
s=s.replace(old,insert+old)
p.write_text(s,encoding='utf-8')
p=runtime/'UI/ProductionRtsSelectionView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('0,0,354,84','0,0,394,90').replace('80,10,260,24,18','80,6,300,30,16').replace('80,38,260,38,15','80,40,300,42,14')
s=s.replace('detail=ui.Text(rect,"Selection details","",80,40,300,42,14);','detail=ui.Text(rect,"Selection details","",80,40,300,42,14);detail.enableAutoSizing=true;detail.fontSizeMin=12;detail.fontSizeMax=14;')
p.write_text(s,encoding='utf-8')
p=runtime/'UI/ProgressionInventoryView.cs';s=p.read_text(encoding='utf-8')
s=s.replace('"BOLSA  "+used','"CARGA  "+used').replace('"Arrastra al equipo o selecciona una pieza.",260,247,288,32,15','"Arrastra las piezas al equipo.\\nLa carga incluye el equipo.",260,247,288,38,15')
p.write_text(s,encoding='utf-8')
# Only validate the touched scope, not all project files.
files=['UI/CoreTacticalHud.cs','UI/ProductionRtsSelectionView.cs','UI/ProgressionInventoryView.cs','UI/TacticalCommandBadge.cs','UI/ProductionUiSkin.cs','UI/InventoryDragHandle.cs','UI/ProductionResourceView.cs','Presentation/ProductionPresentation.cs','Demo/DemoWidgets.cs','Demo/Aethernia21Skin.cs','Demo/UxExperienceView.cs','Demo/DemoSettlementPanel.Catalog.cs','WorldExpansion03/RegionalMiniMap.cs','WorldExpansion03/RegionalMapView.cs','Interaction/InteractionPoint.cs']
for f in files:
 t=(runtime/f).read_text(encoding='utf-8')
 assert '\ufffd' not in t,f
print('UTF-8 valid:',len(files),'files; layout corrected')
