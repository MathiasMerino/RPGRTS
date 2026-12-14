from pathlib import Path
p=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime/Interaction/InteractionPoint.cs');s=p.read_text(encoding='utf-8')
s=s.replace('public string ContextAction','[SerializeField] private string contextActionOverride="";\n        public void ConfigureContextAction(string action)=>contextActionOverride=action??"";\n        public string ContextAction')
s=s.replace('if(TryGetComponent<WorldInteractable>', 'if(!string.IsNullOrEmpty(contextActionOverride))return contextActionOverride;\n                if(TryGetComponent<WorldInteractable>')
p.write_text(s,encoding='utf-8')
