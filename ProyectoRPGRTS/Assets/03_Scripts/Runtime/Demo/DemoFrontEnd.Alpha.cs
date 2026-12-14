using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed partial class DemoFrontEnd
    {
        public bool AlphaLayout;public GameObject AlphaClassOption;
        private Image alphaFigure;private RuntimeClassPreview alphaPreview;private TMPro.TMP_Text alphaModelNotice;
        private TMPro.TMP_Text refinementStats,refinementEquipment,refinementTitle;
        private RuntimeClassPreview Preview(Transform parent,string id,float x,float y,float w,float h,bool interactive=false)
        {
            var mount=DemoWidgets.Rect(parent,"Game model preview",x,y,w,h);ui.Surface(mount,new Color(.04f,.05f,.06f));
            var fallback=DemoWidgets.Rect(mount,"Fallback illustration",8,8,w-16,h-16).gameObject.AddComponent<Image>();fallback.sprite=Presentation.Find(id).Figure;fallback.preserveAspect=true;fallback.raycastTarget=false;
            var output=DemoWidgets.Rect(mount,"Live model",4,4,w-8,h-8).gameObject.AddComponent<RawImage>();output.raycastTarget=interactive;
            var preview=mount.gameObject.AddComponent<RuntimeClassPreview>();preview.Configure(Catalog,id,output,fallback,interactive);return preview;
        }
        private string ModelNotice(string id)
        {
            var entry = Catalog != null ? Catalog.FindEntry(id) : null;
            return entry != null && !entry.IsProvisional && entry.UseReplacement && entry.ReplacementPrefab != null &&
                Catalog.Find(id) == entry.ReplacementPrefab ? "VISTA DEL PERSONAJE" : "ILUSTRACIÓN DE CLASE";
        }
        private void BuildAlphaMain()
        {
            if(Refinement11){BuildRefinementMain();return;}
            var main=Panel(DemoScreen.Main,"Main menu");ui.Surface(DemoWidgets.Rect(main,"Menu leather",48,44,654,652),new Color(.06f,.07f,.07f,.97f));
            PolishTitle(main,"Title","CRÓNICAS\nDE AETHERNIA",80,78,590,134,48);ui.Text(main,"Subtitle",Flow.Content.Subtitle,82,226,560,56,21,TypographyRole.Italic);
            Add(main,"new","Comenzar una aventura",82,306,556,Flow.CreateCharacter);ui.Primary(Controls["new"]);Add(main,"continue","Continuar",82,364,556,()=>Flow.Continue());Add(main,"load","Cargar partida",82,422,556,()=>Flow.Continue());Add(main,"options","Configuración",82,480,270,ShowOptions);Add(main,"credits","Créditos",368,480,270,()=>Show(DemoScreen.Credits));Add(main,"quit","Salir del juego",82,538,556,Quit);
            ui.Text(main,"Development label","EXPLORA · REÚNE TU COMPAÑÍA · FORJA TU REINO",82,606,556,36,16).color=Presentation.Gold;
            var portrait=DemoWidgets.Rect(main,"Monk portrait",766,64,70,82).gameObject.AddComponent<Image>();portrait.sprite=ProductionUiSkin.Head("human","monk")??Presentation.Find("monk").Portrait;portrait.preserveAspect=true;portrait.raycastTarget=false;
            PolishTitle(main,"Featured class","MONJE",858,70,350,Typography!=null?42:38,Typography!=null?28:30);ui.Text(main,"Featured identity","Disciplina · temple · combate marcial",858,114,350,30,17);
            Preview(main,"monk",764,158,440,406);ui.Text(main,"Preview notice",ModelNotice("monk"),764,578,440,30,16).color=Presentation.Gold;ui.Text(main,"World invitation","Una frontera de aldeas, ruinas y caminos por descubrir.",764,624,440,62,21);
        }
        private void BuildAlphaCharacter()
        {
            if(Typography!=null&&Flow.Session.Rules.Civilizations!=null){BuildRefinementCreation();return;}
            var p=Panel(DemoScreen.Character,"Character creation");PolishTitle(p,"Heading","ELIGE TU CAMINO",56,26,1168,46,32);ui.Text(p,"Introduction",Flow.Session.Rules.Civilizations!=null?"Cuatro linajes, tres disciplinas. Elige raza y clase.":"Tres disciplinas, una misma aventura. Elige tu clase.",56,80,1168,30,19);
            var i=0;foreach(var profile in Flow.Session.Rules.Classes)
            {
                var id=profile.Id;var node=Instantiate(AlphaClassOption,p,false);node.name="Class "+id;var r=(RectTransform)node.transform;r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(56,-(138+i++*130));r.sizeDelta=new Vector2(300,112);
                var card=node.GetComponent<ClassCardView>();card.Bind(Presentation.Find(id),()=>{Audio?.Play(FeedbackSound.Select,Vector3.zero,true);ChooseClass(id);},Typography);classCards.Add(id,card);Controls.Add("class-"+id,card.Button);
            }
            var buttons=new System.Collections.Generic.List<Button>();foreach(var item in classCards.Values)buttons.Add(item.Button);for(var n=0;n<buttons.Count;n++){var nav=buttons[n].navigation;nav.mode=Navigation.Mode.Explicit;nav.selectOnUp=buttons[(n+buttons.Count-1)%buttons.Count];nav.selectOnDown=buttons[(n+1)%buttons.Count];buttons[n].navigation=nav;}
            ui.Text(p,"Illustration label","ILUSTRACIÓN DE CLASE",390,116,300,22,14).color=Presentation.Gold;var paper=DemoWidgets.Rect(p,"Concept mount",390,142,300,368);ui.Surface(paper,Color.white,true);alphaFigure=DemoWidgets.Rect(paper,"Selected concept",8,8,284,352).gameObject.AddComponent<Image>();alphaFigure.preserveAspect=true;alphaFigure.raycastTarget=false;
            ui.Text(p,"Model label","VISTA PREVIA DEL PERSONAJE",740,116,484,22,14).color=Presentation.Gold;alphaPreview=Preview(p,ChosenClass,740,142,484,368);alphaModelNotice=ui.Text(p,"Model notice","",740,514,484,20,14);
            ui.Text(p,"Name label","NOMBRE DEL VIAJERO",56,526,300,22,15).color=Presentation.Gold;NameInput=ui.Input(p,"Name","Viajero",56,552,300);classText=ui.Text(p,"Class description","",390,538,834,60,18);
            if(Flow.Session.Rules.Civilizations!=null)
            {var n=0;var row=Typography!=null?596:602;foreach(var race in Flow.Content.Lineages){var id=race.Id;Add(p,"race-"+id,race.Title,56+n++*296,row,280,()=>ChooseRace(id));}lineageText=ui.Text(p,"Lineage description","",56,644,1168,Typography!=null?23:18,15);}
            else {Add(p,"lineage","Cambiar linaje",56,602,204,()=>{lineageIndex=(lineageIndex+1)%Flow.Content.Lineages.Length;RefreshCharacter();});lineageText=ui.Text(p,"Lineage description","",280,606,944,38,15);ui.Text(p,"Racial visual notice",Flow.Content.VisualNotice,56,646,1168,18,14);}
            var bottom=Typography!=null?670:666;Add(p,"character-back","Volver",56,bottom,220,Flow.ShowMain);Add(p,"begin","Comenzar aventura",892,bottom,332,()=>Flow.StartNew(NameInput.text,ChosenClass,ChosenLineage));ui.Primary(Controls["begin"]);RefreshAlphaCharacter();
        }
        private void BuildRefinementCreation()
        {
            var p=Panel(DemoScreen.Character,"Character creation");
            PolishTitle(p,"Heading","ELIGE TU CAMINO",44,24,1192,47,32);
            ui.Text(p,"Introduction","Forja la identidad de quien recorrerá la frontera.",44,79,1192,26,19);
            var choices=DemoWidgets.Rect(p,"Race and class",44,122,254,478);
            ui.Surface(choices,new Color(.065f,.065f,.064f));
            ui.Text(choices,"Race label","01  ·  LINAJE",15,14,224,26,17,TypographyRole.Heading).color=ui.Gold;
            var index=0;
            foreach(var race in Flow.Content.Lineages)
            {
                var id=race.Id;var i=index++;
                var button=ui.Button(choices,"race-"+id,race.Title,14+(i%2)*114,50+(i/2)*49,110,43,()=>ChooseRace(id));
                button.GetComponentInChildren<TMPro.TMP_Text>().fontSize=16;
                Controls.Add("race-"+id,button);
            }
            lineageText=ui.Text(choices,"Lineage description","",16,154,222,63,16);
            ui.Text(choices,"Class label","02  ·  DISCIPLINA",15,226,224,26,17,TypographyRole.Heading).color=ui.Gold;
            index=0;
            foreach(var profile in Flow.Session.Rules.Classes)
            {
                var id=profile.Id;
                var button=ui.Button(choices,"class-"+id,profile.Title,14,263+index++*62,226,52,()=>
                {Audio?.Play(FeedbackSound.Select,Vector3.zero,true);ChooseClass(id);});
                Controls.Add("class-"+id,button);
            }
            alphaPreview=Preview(p,ChosenClass,318,122,565,445,true);
            alphaModelNotice=ui.Text(p,"Model notice","",318,578,565,24,15);
            alphaModelNotice.alignment=TMPro.TextAlignmentOptions.Center;
            var details=DemoWidgets.Rect(p,"Starting character details",903,122,333,478);
            ui.Surface(details,new Color(.065f,.065f,.064f));
            refinementTitle=ui.Text(details,"Selected class","",18,14,297,40,25,TypographyRole.Heading);
            refinementTitle.color=ui.Gold;
            classText=ui.Text(details,"Class description","",18,64,297,76,18);
            ui.Text(details,"Stats heading","ATRIBUTOS INICIALES",18,154,297,25,16,TypographyRole.Heading).color=ui.Gold;
            refinementStats=ui.Text(details,"Starting stats","",18,187,297,168,19);
            ui.Text(details,"Equipment heading","EQUIPO DE PARTIDA",18,362,297,26,16,TypographyRole.Heading).color=ui.Gold;
            refinementEquipment=ui.Text(details,"Starting equipment","",18,398,297,65,17);
            var footer=DemoWidgets.Rect(p,"Begin character",44,620,1192,80);
            ui.Surface(footer,new Color(.065f,.065f,.064f));
            ui.Text(footer,"Name label","NOMBRE DEL VIAJERO",15,9,440,20,14,TypographyRole.Heading).color=ui.Gold;
            NameInput=ui.Input(footer,"Name","Viajero",15,29,464);
            var back=ui.Button(footer,"character-back","Volver",697,23,142,46,Flow.ShowMain);
            Controls.Add("character-back",back);
            var begin=ui.Button(footer,"begin","Comenzar aventura",850,23,326,46,()=>Flow.StartNew(NameInput.text,ChosenClass,ChosenLineage));
            Controls.Add("begin",begin);ui.Primary(begin);
            RefreshRefinementCreation();
        }

        private void RefreshRefinementCreation()
        {
            var rules=Flow.Session.Rules;
            var race=rules.Civilizations.Race(ChosenLineage);
            var state=Flow.CreateStartingState(ChosenClass,ChosenLineage);
            var profile=ProgressionOperations.ResolveProfile(state,rules);
            alphaPreview.ShowClass(ChosenClass,ChosenLineage);
            RaceVisualVariant.Apply(alphaPreview.Model?.transform,rules.Civilizations,ChosenLineage);
            alphaModelNotice.text=alphaPreview.Model!=null?"Arrastra para girar · Rueda para acercar":"Ilustración de respaldo · Modelo no disponible";
            if(alphaPreview.Model?.GetComponent<RacialVisualIdentity>()?.ProvisionalFallback==true&&ChosenLineage!="human")alphaModelNotice.text="Representación de respaldo · Atributos de "+race.Title;
            foreach(var item in rules.Classes)RefinementSelect(Controls["class-"+item.Id],item.Title,item.Id==ChosenClass);
            foreach(var item in Flow.Content.Lineages)RefinementSelect(Controls["race-"+item.Id],item.Title,item.Id==ChosenLineage);
            lineageText.text=race.Trait;
            refinementTitle.text=profile.Title+" · "+race.Title;
            classText.text=Flow.Content.ClassDescription(ChosenClass);
            var items=rules.Progression?.Items;
            var damage=HeroActionRules.AttackDamage(profile,HeroActionRules.WeaponBonus(state,items));
            var defense=HeroActionRules.Defense(profile)+EquipmentOperations.ArmourBonus(state,items);
            var a=profile.Combat?.Attributes;
            refinementStats.text=$"{profile.Health} PV  ·  Defensa {defense}\nDaño {damage}  ·  Alcance {profile.Range:0.#} m\nMovimiento {profile.Speed:0.#} m/s\nIniciativa 1d20 + {HeroActionRules.InitiativeBonus(profile)}";
            if(a.HasValue)refinementStats.text+=$"\nFUE {a.Value[HeroAttribute.Strength]}   DES {a.Value[HeroAttribute.Dexterity]}   CON {a.Value[HeroAttribute.Constitution]}\nINT {a.Value[HeroAttribute.Intelligence]}   SAB {a.Value[HeroAttribute.Wisdom]}   CAR {a.Value[HeroAttribute.Charisma]}";
            refinementEquipment.text=(ItemCatalog.Find(state.Weapon,items)?.Title??"Sin arma")+" · "+(ItemCatalog.Find(state.Armour,items)?.Title??"Sin armadura");
            Controls["begin"].interactable=rules.Civilizations.Allows(ChosenLineage,ChosenClass);
        }

        private void RefinementSelect(Button button,string title,bool selected)
        {
            var label=button.GetComponentInChildren<TMPro.TMP_Text>();
            label.text=(selected?"[X] ":"")+title;
            label.color=selected?ui.Gold:ui.Ink;
        }

        private void RefreshAlphaCharacter(){if(refinementStats!=null){RefreshRefinementCreation();return;}RefreshPolishedCharacter();alphaFigure.sprite=Presentation.Find(ChosenClass).Figure;alphaPreview.ShowClass(ChosenClass,ChosenLineage);alphaModelNotice.text=ModelNotice(ChosenClass);if(Flow.Session.Rules.Civilizations!=null){var race=Flow.Session.Rules.Civilizations.Race(ChosenLineage);RaceVisualVariant.Apply(alphaPreview.Model?.transform,Flow.Session.Rules.Civilizations,ChosenLineage);var profile=Flow.Session.Rules.Find(ChosenClass);classText.text=profile.Title+" · "+(profile.Health+race.MaximumHealth)+" PV · "+(profile.Speed+race.Speed).ToString("0.#")+"m/s · alcance "+profile.Range+"m\n"+Flow.Content.ClassDescription(ChosenClass);lineageText.text=race.Title+" · "+race.Trait+" · Todas las clases / cultura independiente";}}
    }
}
