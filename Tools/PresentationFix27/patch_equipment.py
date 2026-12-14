from pathlib import Path
r=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd().resolve()==r.resolve()
base=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=base/'Presentation/CharacterVisualModel.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('private HumanoidAnimationDriver animationDriver;','''private HumanoidAnimationDriver animationDriver;
        [SerializeField] private bool combatEquipmentOnly;
        private bool combatPresentation;
        private string shownWeapon,shownArmour;
        public bool ContextualEquipment=>combatEquipmentOnly;
        public void ConfigureContextualEquipment(bool value){combatEquipmentOnly=value;RefreshEquipment();}
        public void SetCombatPresentation(bool value){if(combatPresentation==value)return;combatPresentation=value;if(combatEquipmentOnly)RefreshEquipment();}
        private void RefreshEquipment()
        {
            var armed=!combatEquipmentOnly||combatPresentation;
            if(trainingSword!=null)trainingSword.SetActive(armed&&shownWeapon=="training-sword");
            if(clothArmour!=null)clothArmour.SetActive(shownArmour=="cloth");
            foreach(var binding in bindings)if(Owned(binding.Visual))
                binding.Visual.SetActive(!string.IsNullOrEmpty(binding.ItemId)&&binding.ItemId==(binding.Source==EquipmentStateSource.Weapon?shownWeapon:shownArmour)&&(binding.Source!=EquipmentStateSource.Weapon||armed));
        }''')
start=s.index('            var weapon=ItemCatalog.Visual(state.Weapon);')
end=s.index('            if (animationDriver != null)',start)
s=s[:start]+'''            shownWeapon=ItemCatalog.Visual(state.Weapon);shownArmour=ItemCatalog.Visual(state.Armour);
            RefreshEquipment();
'''+s[end:];p.write_text(s,encoding='utf-8')
p=base/'Presentation/CharacterVisualPresenter.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('Model.ApplyEquipment(session.State);','Model.ApplyEquipment(session.State);Model.SetCombatPresentation(session.Mode==PrototypeMode.TurnCombat||session.Mode==PrototypeMode.Rts);')
p.write_text(s,encoding='utf-8')
p=base/'Presentation/CharacterCombatAnimationPresenter.cs';s=p.read_text(encoding='utf-8-sig')
a='driver.SetCombat(fighting);'
assert a in s;s=s.replace(a,a+'visuals.Model.SetCombatPresentation(fighting||pending.Count>0||Time.time<nextAction);',1);p.write_text(s,encoding='utf-8')
p=base/'Presentation/SupportVisualFactory.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('var node=model.gameObject;model.BindActor(unit);','var node=model.gameObject;model.BindActor(unit);model.SetCombatPresentation(true);')
p.write_text(s,encoding='utf-8')
p=base/'Presentation/EnemyCombatVisual.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('var model=visual.GetComponent<CharacterVisualModel>();if(', 'var model=visual.GetComponent<CharacterVisualModel>();model.SetCombatPresentation(true);if(')
p.write_text(s,encoding='utf-8')
p=base/'Presentation/RacialVisualIdentity.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('public bool DerivedFromExisting=true;','public bool DerivedFromExisting=true;\n        public bool PreserveNativeScale;\n        public bool ProvisionalFallback;')
p.write_text(s,encoding='utf-8')
p=base/'Civilizations/RaceVisualVariant.cs';s=p.read_text(encoding='utf-8-sig')
a='view.expected=model.GetComponent<RacialVisualIdentity>()?.RaceId==race?view.baseline:'
assert a in s;s=s.replace(a,'var identity=model.GetComponent<RacialVisualIdentity>();view.expected=identity!=null&&(identity.PreserveNativeScale||identity.RaceId==race)?view.baseline:')
p.write_text(s,encoding='utf-8')
p=base/'Demo/DemoFrontEnd.Alpha.cs';s=p.read_text(encoding='utf-8-sig')
a='alphaModelNotice.text=alphaPreview.Model!=null?"Arrastra para girar · Rueda para acercar":"Ilustración de respaldo · Modelo no disponible";'
b=a+'\n            if(alphaPreview.Model?.GetComponent<RacialVisualIdentity>()?.ProvisionalFallback==true&&ChosenLineage!="human")alphaModelNotice.text="Cuerpo humano provisional · Se conservan los atributos de "+race.Title;'
assert a in s;s=s.replace(a,b,1);p.write_text(s,encoding='utf-8')
print('Opt-in equipment presentation; legacy defaults retained. Native-scale clean racial fallback and explicit creation label prepared.')
