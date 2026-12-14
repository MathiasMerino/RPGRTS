from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/WorldExpansion03/WorldCampaignOperations.cs');s=p.read_text(encoding='utf-8-sig');old='''        public static bool ChooseConvoy(PrototypeState s,SettlementRules rules,string choice)
        {
            if(!Has(s,ConvoyFight)||Has(s,ConvoyClaimed)||(choice!="aid"&&choice!="keep")||!WorldOperations.CanAdd(s,1))return false;''';new='''        public static string ConvoyChoiceError(PrototypeState s,string choice)
        {
            if(!Has(s,ConvoyFight))return "Primero debes despejar el convoy.";
            if(Has(s,ConvoyClaimed))return "La elección del convoy ya está guardada.";
            if(choice!="aid"&&choice!="keep")return "Elige uno de los dos destinos de la carga.";
            if(!WorldOperations.CanAdd(s,1))return "Bolsa llena: libera 1 espacio para recibir el fragmento.";
            return null;
        }
        public static bool ChooseConvoy(PrototypeState s,SettlementRules rules,string choice)
        {
            if(ConvoyChoiceError(s,choice)!=null)return false;'''
assert old in s;s=s.replace(old,new);p.write_text(s,encoding='utf-8')
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Interaction/WorldExploration.cs');s=p.read_text(encoding='utf-8-sig');s=s.replace('        private Action confirm;','        private Action confirm;\n        private bool convoyChoice;');s=s.replace('            speaker = null; confirm = null; alternative = null;','            speaker = null; confirm = null; alternative = null; convoyChoice = false;');s=s.replace('            Close(); action?.Invoke();','''            if(convoyChoice)
            {
                var error=WorldCampaignOperations.ConvoyChoiceError(s.State,"aid");
                if(error!=null){body.text=error+"\\nEsc: cerrar · I: inventario. Puedes vender objetos en tu reino.";s.Say(error);return;}
            }
            Close(); action?.Invoke();''');s=s.replace('private void ResetDialogueLayout(){dialogue.sizeDelta','private void ResetDialogueLayout(){convoyChoice=false;dialogue.sizeDelta');needle='''            dialogue.sizeDelta=new Vector2(740,408);Place(title.rectTransform''';replacement='''            convoyChoice=true;
            var error=WorldCampaignOperations.ConvoyChoiceError(Flow.Session.State,"aid");
            if(error!=null)body.text=error+"\\nEsc: cerrar · I: inventario. Puedes vender objetos en tu reino.";
            dialogue.sizeDelta=new Vector2(740,408);Place(title.rectTransform''';assert needle in s;s=s.replace(needle,replacement);p.write_text(s,encoding='utf-8')
print('Minimal convoy inventory feedback/retained choice applied; reward rules unchanged')
