using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.EventSystems;
namespace Aethernia
{
 // One owner for Escape. InputAction callbacks and Update share the same frame claim.
 [DefaultExecutionOrder(-9000)] public sealed class UiEscapeRouter:MonoBehaviour
 {
  public static UiEscapeRouter Active{get;private set;}public static bool LegacyPressed=>Active==null&&Keyboard.current?.escapeKey.wasPressedThisFrame==true;
  DemoFlow flow;bool held;int claimedFrame=-1;public int RoutedCount{get;private set;}
  public void Configure(DemoFlow source){flow=source;Active=this;}
  void Update(){if(Keyboard.current?.escapeKey.isPressed!=true)held=false;else if(!held&&Keyboard.current.escapeKey.wasPressedThisFrame)Handle();}
  public bool Handle(){if(flow==null||held||claimedFrame==Time.frameCount)return false;held=true;claimedFrame=Time.frameCount;RoutedCount++;
   if(flow.Front.HandleEscape())return true;if(!flow.IsPlaying)return true;
   if(UiInputGuard.IsTyping){EventSystem.current?.SetSelectedGameObject(null);return true;}
   var level=FindAnyObjectByType<LevelCelebrationView>();if(level?.Visible==true){if(level.ReadyToConfirm)level.Dismiss(false);return true;}
   var dialogue=flow.GetComponent<WorldExploration>();if(dialogue?.DialogueOpen==true){dialogue.Close();return true;}
   var cargo=FindAnyObjectByType<LostCargoView>();if(cargo?.IsDialogueOpen==true){cargo.CloseDialogue();return true;}
   var guide=flow.GetComponent<AdventurerGuideView>();if(guide?.SettingsOpen==true){guide.CloseSettings();return true;}
   var kingdom=flow.GetComponent<KingdomPanel>();if(kingdom?.PreparationOpen==true){kingdom.ClosePreparation();return true;}
   if(kingdom?.TradeOpen==true){kingdom.CloseManualTrade();return true;}
   var party=UnityEngine.Object.FindAnyObjectByType<ExpeditionPanel>();if(party?.IsOpen==true){party.Close();return true;}
   var map=flow.GetComponent<RegionalMapView>();if(map?.IsOpen==true){map.Close();return true;}
   var merchant=flow.GetComponent<EquipmentMerchant>();if(merchant?.IsOpen==true){merchant.Close();return true;}
   var rest=flow.GetComponent<CampRestSystem>();if(rest?.IsOpen==true){rest.Close();return true;}
   if(kingdom?.IsOpen==true){kingdom.Close();return true;}
   var hud=flow.ExistingHud.CompactView;if(hud.WindowOpen||hud.HelpOpen){flow.ExistingHud.ClosePanels();return true;}
   if(flow.Session.Mode==PrototypeMode.Construction){if(!flow.Director.Construction.CancelPlacement())flow.Director.Execute("explore");return true;}
   if(kingdom?.ContextualOpen==true){kingdom.CloseContextual();return true;}
   if(flow.Director.Encounter.GridEnabled){flow.Director.Encounter.CancelMovementSelection();return true;}
   if(flow.Session.WorldUiOpen)return true;flow.Front.ShowPause();return true;
  }
  void OnDestroy(){if(Active==this)Active=null;}
 }
}
