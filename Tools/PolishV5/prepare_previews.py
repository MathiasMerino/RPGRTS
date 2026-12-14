from pathlib import Path
p=Path('Tools/PolishV5/PreviewWarriors.cs');s=p.read_text()
s=s.replace('V5PreviewWarriors','V5PreviewMages').replace('_warrior_V5','_mage_V5').replace('-warrior-gear.png','-mage-gear.png').replace('grip-preview.json','mage-grip-preview.json')
s=s.replace('rows.Add(new{race,applied', '''camera.transform.SetPositionAndRotation(center+new Vector3(0,0,-4),Quaternion.LookRotation(Vector3.forward));p.BeginStaticPreview(new Rect(0,0,960,960));p.Render(true);var back=p.EndStaticPreview();File.WriteAllBytes("Logs/PolishV5/"+race+"-mage-cape.png",back.EncodeToPNG());Object.DestroyImmediate(back);rows.Add(new{race,applied''')
Path('Tools/PolishV5/PreviewMages.cs').write_text(s)
