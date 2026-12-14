from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME')
assert Path.cwd().resolve()==r.resolve()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Validation/WindowsPlayable01Route.cs'
s=p.read_text(encoding='utf-8-sig')
start=s.index('        static IEnumerator KeyInput(')
end=s.index('        static IEnumerator Walk(',start)
s=s[:start]+'''        static IEnumerator KeyInput(Key key,float hold=.1f)
        {
            var bg=InputSystem.settings.backgroundBehavior;var mode=InputSystem.settings.updateMode;var focus=InputSystem.settings.editorInputBehaviorInPlayMode;
            Keyboard keyboard=null;
            void BeforeUpdate(){if(keyboard!=null&&keyboard.added)InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));}
            void AfterUpdate(){if(keyboard!=null&&keyboard.added)keyboard.MakeCurrent();}
            try
            {
                // QA only: configure background handling BEFORE adding the virtual keyboard.
                InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
                keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.EnableDevice(keyboard);keyboard.MakeCurrent();
                InputSystem.onBeforeUpdate+=BeforeUpdate;InputSystem.onAfterUpdate+=AfterUpdate;
                InputSystem.Update();
                var until=Time.realtimeSinceStartup+hold;
                while(Time.realtimeSinceStartup<until){yield return null;InputSystem.Update();}
                var motor=UnityEngine.Object.FindAnyObjectByType<DemoHeroMotor>();
                File.AppendAllText(Path.Combine(Folder,"input-diagnostic.txt"),$"{key}|focused={Application.isFocused}|enabled={keyboard.enabled}|virtual={keyboard.deviceId}|current={Keyboard.current?.deviceId}|pressed={keyboard[key].isPressed}|ticks={motor?.UpdateTicks}|read={motor?.LastReadInput}|blocked={motor?.LastBlocked}|canControl={motor?.CanControl}\\\\n");
                InputSystem.onBeforeUpdate-=BeforeUpdate;InputSystem.onAfterUpdate-=AfterUpdate;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();yield return null;
            }
            finally
            {
                InputSystem.onBeforeUpdate-=BeforeUpdate;InputSystem.onAfterUpdate-=AfterUpdate;
                if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior=bg;InputSystem.settings.updateMode=mode;InputSystem.settings.editorInputBehaviorInPlayMode=focus;
            }
        }
''' +s[end:]
p.write_text(s,encoding='utf-8')
p=r/'Tools/VisibleFix26/Build.cs';s=p.read_text(encoding='utf-8')
s=s.replace('public static object Run(){','public static object Run()=>Build("Aethernia_FullPower26");\\n public static object R2()=>Build("Aethernia_FullPower26_R2");\\n static object Build(string folder){')
s=s.replace('Path.GetFullPath("../Builds/Aethernia_FullPower26/CronicasDeAethernia.exe")','Path.GetFullPath("../Builds/"+folder+"/CronicasDeAethernia.exe")')
s=s.replace('"Logs/VisibleFix26/build.json"','"Logs/VisibleFix26/"+(folder.EndsWith("_R2")?"build-r2":"build")+".json"')
s=s.replace('"Logs/VisibleFix26/build-messages.txt"','"Logs/VisibleFix26/"+(folder.EndsWith("_R2")?"build-r2-messages":"build-messages")+".txt"')
p.write_text(s.replace('\\n','\n'),encoding='utf-8')
print('QA virtual keyboard scoped current/state per update; ordinary controls unchanged. Separate R2 build entry.')
