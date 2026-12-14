using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Aethernia
{
    public sealed partial class DemoFrontEnd
    {
        public bool Refinement11 => Flow != null && Flow.GetComponent<WorldV10>() != null;
        private GameObject confirmation;
        private TMP_Text saveIndicator;
        private Texture2D menuGradient;private int pauseOpenedFrame=-1;private float pauseOpenedAt=-1;
        private void EventSystemSelection(DemoScreen next)
        {
            var id=next==DemoScreen.Main?"new":next==DemoScreen.Character?"class-"+ChosenClass:next==DemoScreen.Pause?"pause-resume":null;
            if(id!=null&&Controls.TryGetValue(id,out var button))EventSystem.current?.SetSelectedGameObject(button.gameObject);
        }
        private void BuildRefinementMain()
        {
            var main=Panel(DemoScreen.Main,"Main menu");
            main.Find("Atmosphere").GetComponent<Image>().color=new Color(.015f,.025f,.025f,.12f);
            var wash=DemoWidgets.Stretch(main,"Cinematic shade").gameObject.AddComponent<RawImage>();
            menuGradient=new Texture2D(256,1,TextureFormat.RGBA32,false){name="Aethernia menu shade",wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<256;i++)menuGradient.SetPixel(i,0,new Color(.025f,.032f,.032f,Mathf.Lerp(.98f,.05f,Mathf.SmoothStep(0,1,i/190f))));
            menuGradient.Apply();wash.texture=menuGradient;wash.raycastTarget=false;
            PolishTitle(main,"Title","CRÓNICAS\nDE AETHERNIA",74,86,540,126,46);
            DemoWidgets.Fill(DemoWidgets.Rect(main,"Title rule",78,278,318,2),ui.Gold,false);
            MenuLink(main,"new","Nueva partida",316,RequestNewGame);
            MenuLink(main,"continue","Continuar",374,()=>Flow.Continue());
            MenuLink(main,"load","Cargar partida",432,ShowSaveBrowser);
            MenuLink(main,"options","Opciones",490,ShowOptions);
            MenuLink(main,"credits","Créditos",548,()=>Show(DemoScreen.Credits));
            MenuLink(main,"quit","Salir",606,()=>Confirm("¿Salir de Aethernia?",Quit));
            saveIndicator=ui.Text(main,"Save indicator","",438,385,110,26,14);saveIndicator.color=ui.Gold;
        }
        private void MenuLink(Transform parent,string id,string text,float y,Action action)
        {
            var rect=DemoWidgets.Rect(parent,id,78,y,370,46);var hit=DemoWidgets.Fill(rect,Color.clear);var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=hit;button.transition=Selectable.Transition.None;
            button.onClick.AddListener(()=>{Audio?.Play(FeedbackSound.Select,Vector3.zero,true);action();});Controls.Add(id,button);
            var caption=ui.Text(rect,"Caption",text,18,0,340,46,25,TypographyRole.Heading);caption.verticalAlignment=VerticalAlignmentOptions.Middle;
            var accent=DemoWidgets.Fill(DemoWidgets.Rect(rect,"Selection accent",0,12,3,22),Color.clear,false);
            var motion=rect.gameObject.AddComponent<CinematicMenuLink>();motion.Caption=caption;motion.Accent=accent;
        }
        private void RequestNewGame()
        {
            if(Flow.HasSave())Confirm("¿Comenzar una nueva historia?\nSe conservarán tus aventuras actuales en el archivo de partidas.",Flow.CreateCharacter);
            else Flow.CreateCharacter();
        }
        private void Confirm(string text,Action action)
        {
            if(confirmation!=null)Destroy(confirmation);
            var overlay=DemoWidgets.Stretch(transform,"Confirm action");confirmation=overlay.gameObject;
            DemoWidgets.Fill(overlay,new Color(0,0,0,.78f));
            var box=DemoWidgets.Rect(overlay,"Confirmation",370,226,540,260);ui.Surface(box,new Color(.055f,.062f,.06f));
            ui.Text(box,"Question",text,28,28,484,110,21);
            var no=ui.Button(box,"Cancel confirmation","Cancelar",28,174,222,48,()=>{Destroy(confirmation);confirmation=null;});
            ui.Button(box,"Accept confirmation","Confirmar",274,174,238,48,()=>{Destroy(confirmation);confirmation=null;action();});
            EventSystem.current?.SetSelectedGameObject(no.gameObject);
        }
        private void BuildRefinementPause()
        {
            var p=Panel(DemoScreen.Pause,"Pause menu");p.Find("Atmosphere").GetComponent<Image>().color=new Color(.01f,.015f,.015f,.78f);
            var box=DemoWidgets.Rect(p,"Pause frame",418,54,444,612);ui.Surface(box,new Color(.055f,.062f,.06f));
            PolishTitle(box,"Pause title","UN ALTO EN EL CAMINO",28,24,388,62,25);
            string[] ids={"pause-resume","pause-save","pause-load","pause-options","pause-controls","pause-title","pause-quit"};
            string[] labels={"Reanudar partida","Guardar partida","Cargar partida","Configuración","Controles","Menú principal","Salir del juego"};
            Action[] commands={Flow.Resume,ShowSaveWriter,ShowSaveBrowser,ShowOptions,()=>Show(DemoScreen.Controls),()=>Confirm("¿Guardar y volver al menú?",()=>Flow.ReturnToTitle()),()=>Confirm("¿Salir?\nSe perderá el progreso que no hayas guardado.",Quit)};
            for(int i=0;i<ids.Length;i++)Add(box,ids[i],labels[i],28,103+i*65,388,commands[i]);
            ui.Primary(Controls["pause-resume"]);
            var controlsPage=Panel(DemoScreen.Controls,"Controls");var card=DemoWidgets.Rect(controlsPage,"Controls frame",270,100,740,510);ui.Surface(card,new Color(.055f,.062f,.06f));
            PolishTitle(card,"Controls heading","CONTROLES",34,26,672,52,30);
            ui.Text(card,"Controls list","EXPLORACIÓN\nWASD · Caminar     E · Interactuar     Rueda · Zoom\nI · Inventario     C · Personaje     J · Registro\n\nCOMBATE\nSelecciona una acción y después su objetivo.\nMover · Elige destino     Fin de turno · Cede la iniciativa\n\nREINO\nB · Construir     Clic izquierdo · Seleccionar\nClic derecho · Ordenar     Esc · Cancelar o pausa\n\nF5 · Guardar     F9 · Cargar     P / Esc · Pausa",34,96,672,320,19);
            Add(card,"controls-back","Volver",34,440,672,ShowPause);
        }
        public void ShowPause()
        {
            if(!Refinement11){ShowOptions();return;}
            pauseOpenedAt=Time.realtimeSinceStartup;pauseOpenedFrame=Time.frameCount;Flow.ExistingHud.ClosePanels();Flow.Pause();Show(DemoScreen.Pause);
            EventSystem.current?.SetSelectedGameObject(Controls["pause-resume"].gameObject);
        }
        public bool HandleEscape()
        {
            if(!Refinement11)return false;
            if(confirmation!=null){Destroy(confirmation);confirmation=null;return true;}
            if(Screen==DemoScreen.Pause){Flow.Resume();return true;}
            if(Screen==DemoScreen.Saves||Screen==DemoScreen.Controls||Screen==DemoScreen.Options){if(Flow.IsPlaying)ShowPause();else ShowMain();return true;}
            return false;
        }
        private void Update(){if(UiEscapeRouter.LegacyPressed)HandleEscape();}
        private void OnDestroy(){if(menuGradient!=null)Destroy(menuGradient);}
    }
}
