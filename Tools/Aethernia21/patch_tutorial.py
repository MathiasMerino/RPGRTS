from pathlib import Path
root=Path.cwd()
assert str(root).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/World/GameSession.cs'
s=p.read_text(encoding='utf-8-sig')
a='        public bool CompleteInteraction(string id, string title)\n'
assert s.count(a)==1
s=s.replace(a,'''        public event Action<string> InteractionSucceeded;
        public bool CompleteInteraction(string id, string title)
        {
            var result=ResolveInteraction(id,title);
            if(result)InteractionSucceeded?.Invoke(id);
            return result;
        }
        private bool ResolveInteraction(string id, string title)
''')
p.write_text(s,encoding='utf-8')
p=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/UxExperienceView.cs'
s=p.read_text(encoding='utf-8-sig')
a='            var ui=Flow.Front.CreateWidgets();'
assert s.count(a)==1
s=s.replace(a,a+'''
            if(Flow.GetComponent<Chapter01Flow>()!=null && Flow.GetComponent<GuidedIntroduction>()==null)
                Flow.gameObject.AddComponent<GuidedIntroduction>().Configure(Flow,ui);''')
p.write_text(s,encoding='utf-8')
print('Tutorial observes successful interactions and RTS orders; skip/replay are additive')
