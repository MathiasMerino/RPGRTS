from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Presentation/ProductionPresentation.cs');s=p.read_text();s=s.replace('flow.Session.AdditionalInteraction+=Interact;Refresh();','flow.Session.AdditionalInteraction+=Interact;var rts=gameObject.GetComponent<ProductionRtsSelectionView>()??gameObject.AddComponent<ProductionRtsSelectionView>();rts.Flow=flow;Refresh();');p.write_text(s)
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/UI/CoreTacticalHud.cs');s=p.read_text().replace('5,34,110,2','5,34,94,2');s=s.replace('+"\\\\n"+','+"\\n"+').replace('disponibles\\\\n','disponibles\\n');p.write_text(s)
p=Path('Tools/VisualProduction06/build_icon_props.py');s=p.read_text().replace('9 original prop sources','10 original prop sources');p.write_text(s)
