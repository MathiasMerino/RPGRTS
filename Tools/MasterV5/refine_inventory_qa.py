from pathlib import Path
p=Path('Tools/MasterV5/InventoryExtendedQA.cs');s=p.read_text(encoding='utf-8').replace('f.GetComponent<ProgressionInventoryView>().GetComponentsInChildren<TMPro.TMP_Text>()','f.ExistingHud.CompactView.Window.transform.Find("Progression inventory").GetComponentsInChildren<TMPro.TMP_Text>()')
p.write_text(s,encoding='utf-8')
s=Path('Tools/VisualProduction06/FinalReviewQA.cs').read_text(encoding='utf-8').replace('VP6FinalReview','MasterV5FinalReview').replace('Logs/VisualProduction06/','Logs/MasterV5/').replace('f.StartNew("Viajero","warrior","human")','f.StartNew("Viajero","warrior","elf")')
Path('Tools/MasterV5/FinalReviewQA.cs').write_text(s,encoding='utf-8')
