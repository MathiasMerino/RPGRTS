from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Tutorial12/Tutorial122Context.cs';s=p.read_text(encoding='utf-8-sig');at=s.index('    if(!Selected(f,index))');s=s[:at]+'''    if(k.PreparationOpen)return Tip("confirm","CONFIRMA LOS SUMINISTROS",k.PreparationError??"Reserva 2 alimentos al confirmar. Cancelar no cuesta nada; no se cobrará dos veces.","supplies-confirm");
'''+s[at:];p.write_text(s,encoding='utf-8')
p=b/'CampaignMasterV8/CampaignGuidance.cs';s=p.read_text(encoding='utf-8-sig').replace('else if(!Has(KingdomOperations.Supplies))destination=centre;','else if(!Has(KingdomOperations.Supplies))destination=!s.Companions.Any(c=>c.SpecialId==KingdomOperations.CompanionId)?chapter.CampPosition:centre;');p.write_text(s,encoding='utf-8')
p=b/'Tutorial12/AdventurerGuideView.cs';s=p.read_text(encoding='utf-8-sig').replace('public sealed class AdventurerGuideView','[DefaultExecutionOrder(700)] public sealed class AdventurerGuideView');p.write_text(s,encoding='utf-8')
