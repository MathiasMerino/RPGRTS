from pathlib import Path
b=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=b/'Demo/DemoFrontEnd.Refinement11.cs';s=p.read_text(encoding='utf-8-sig');a=s.index('        private void Update()');z=s.index('        private void OnDestroy()',a)
s=s[:a]+'''        public bool HandleEscape()
        {
            if(!Refinement11)return false;
            if(confirmation!=null){Destroy(confirmation);confirmation=null;return true;}
            if(Screen==DemoScreen.Pause){Flow.Resume();return true;}
            if(Screen==DemoScreen.Saves||Screen==DemoScreen.Controls||Screen==DemoScreen.Options){if(Flow.IsPlaying)ShowPause();else ShowMain();return true;}
            return false;
        }
        private void Update(){if(UiEscapeRouter.LegacyPressed)HandleEscape();}
'''+s[z:];p.write_text(s,encoding='utf-8')
p=b/'UI/VerticalSliceHud.cs';s=p.read_text(encoding='utf-8-sig').replace('private void ClosePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)\n        {','private void ClosePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)\n        {\n            if(UiEscapeRouter.Active!=null){UiEscapeRouter.Active.Handle();return;}');p.write_text(s,encoding='utf-8')
p=b/'UI/LostCargoView.cs';s=p.read_text(encoding='utf-8-sig').replace('public void ShowDialogue()', 'public bool IsDialogueOpen=>open;\n        public void ShowDialogue()');p.write_text(s,encoding='utf-8')
