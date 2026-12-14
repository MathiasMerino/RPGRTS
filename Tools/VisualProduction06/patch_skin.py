from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoWidgets.cs');s=p.read_text(encoding='utf-8')
s=s.replace('if(action!=null)result.onClick.AddListener(action);return result;','if(action!=null)result.onClick.AddListener(action);ProductionUiSkin.Button(result);return result;')
s=s.replace('if(action!=null)b.onClick.AddListener(action);return b;','if(action!=null)b.onClick.AddListener(action);ProductionUiSkin.Button(b);return b;')
s=s.replace('image.type=Image.Type.Sliced;}return image;','image.type=Image.Type.Sliced;}ProductionUiSkin.Panel(image,paper);return image;')
p.write_text(s,encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/Aethernia21Skin.cs');s=p.read_text(encoding='utf-8')
s=s.replace('var sprite=Resources.Load<Sprite>', 'if(ProductionUiSkin.Art("Skin/Panel")!=null){var control=target.GetComponent<UnityEngine.UI.Button>();if(control!=null)ProductionUiSkin.Button(control);else ProductionUiSkin.Panel(image);return;}\n            var sprite=Resources.Load<Sprite>')
p.write_text(s,encoding='utf-8')
