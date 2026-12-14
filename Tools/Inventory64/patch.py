from pathlib import Path
root=Path('ProyectoRPGRTS/Assets/03_Scripts/Runtime')
p=root/'World/WorldOperations.cs';s=p.read_text(encoding='utf-8-sig');old='        public static bool CanAdd(PrototypeState state, int count) => count > 0 && count <= 8 && state.Items.Sum(i => (long)i.Count) + count <= 8;';new='''        public const int InventoryCapacity=64, MissionCapacity=64, MaximumItemStack=64;
        // Keep the existing item/save representation; mission cargo has its own allowance.
        public static bool IsMissionItem(string id)=>id=="umbral-shard"||ItemCatalog.Find(id)?.Kind==ItemKind.Quest;
        public static long InventoryUsed(PrototypeState s)=>s.Items.Where(i=>!IsMissionItem(i.Id)).Sum(i=>(long)i.Count);
        public static long MissionUsed(PrototypeState s)=>s.Items.Where(i=>IsMissionItem(i.Id)).Sum(i=>(long)i.Count);
        public static bool ValidInventory(PrototypeState s)=>s.Items!=null&&s.Items.All(i=>i!=null&&KnownItem(i.Id)&&i.Count>0&&i.Count<=MaximumItemStack)&&
            s.Items.Select(i=>i.Id).Distinct().Count()==s.Items.Count&&InventoryUsed(s)<=InventoryCapacity&&MissionUsed(s)<=MissionCapacity;
        public static bool CanAdd(PrototypeState state,int count)=>count>0&&count<=InventoryCapacity&&InventoryUsed(state)+count<=InventoryCapacity;
        public static bool CanAdd(PrototypeState state,string id,int count)=>CanAdd(state,new[]{new ItemStack(id,count)});
        public static bool CanAdd(PrototypeState state,System.Collections.Generic.IEnumerable<ItemStack> items)
        {
            if(items==null||!ValidInventory(state))return false;
            var added=items.ToArray();
            if(added.Length==0||added.Any(i=>i==null||!KnownItem(i.Id)||i.Count<=0||i.Count>MaximumItemStack))return false;
            if(InventoryUsed(state)+added.Where(i=>!IsMissionItem(i.Id)).Sum(i=>(long)i.Count)>InventoryCapacity||
                MissionUsed(state)+added.Where(i=>IsMissionItem(i.Id)).Sum(i=>(long)i.Count)>MissionCapacity)return false;
            return added.GroupBy(i=>i.Id).All(g=>(state.Items.Find(i=>i.Id==g.Key)?.Count??0)+g.Sum(i=>(long)i.Count)<=MaximumItemStack);
        }''';assert old in s;s=s.replace(old,new).replace('!KnownItem(id) || !CanAdd(state, count)','!KnownItem(id) || !CanAdd(state, id, count)');p.write_text(s,encoding='utf-8')
p=root/'Persistence/PrototypeSaveStore.cs';s=p.read_text(encoding='utf-8-sig');old='''            if (s.Items.Any(i => i == null || !WorldOperations.KnownItem(i.Id) || i.Count <= 0 || i.Count > 8) || s.Items.Sum(i => (long)i.Count) > 8) return false;
            if (s.Items.Select(i => i.Id).Distinct().Count() != s.Items.Count) return false;''';assert old in s;s=s.replace(old,'            if (!WorldOperations.ValidInventory(s)) return false;');p.write_text(s,encoding='utf-8')
p=root/'World/EquipmentOperations.cs';s=p.read_text(encoding='utf-8-sig').replace('state.Items.Sum(i=>i.Count)>8','!WorldOperations.ValidInventory(state)');old='var count=rules.DungeonLoot.Sum(i=>i.Count);if(!WorldOperations.CanAdd(state,count)||rules.DungeonLoot.Any(i=>!WorldOperations.KnownItem(i.Id)||i.Count<=0))return false;';assert old in s;s=s.replace(old,'if(!WorldOperations.CanAdd(state,rules.DungeonLoot))return false;');p.write_text(s,encoding='utf-8')
p=root/'WorldExpansion03/CampaignGrowth.cs';s=p.read_text(encoding='utf-8-sig').replace('s.Gold>=6&&Owns(s,"umbral-shard")','s.Gold>=6&&WorldOperations.CanAdd(s,"warden-sigil",1)&&Owns(s,"umbral-shard")');p.write_text(s,encoding='utf-8')
p=root/'WorldExpansion03/WorldCampaignOperations.cs';s=p.read_text(encoding='utf-8-sig').replace('Has(s,Intro)||!WorldOperations.CanAdd(s,1)','Has(s,Intro)||!WorldOperations.CanAdd(s,"frontier-dispatch",1)').replace('if(!Has(s,Camp)||Has(s,ScoutReward)||!s.Items.Any','if(!Has(s,Camp)||Has(s,ScoutReward)||!WorldOperations.CanAdd(s,"field-bow",1)||!s.Items.Any').replace('if(!WorldOperations.CanAdd(s,1))return "Bolsa llena: libera 1 espacio para recibir el fragmento.";','if(!WorldOperations.CanAdd(s,"umbral-shard",1))return "La bolsa de misión está llena; conserva la elección pendiente.";');p.write_text(s,encoding='utf-8')
p=root/'UI/ProgressionInventoryView.cs';s=p.read_text(encoding='utf-8-sig').replace('var used=s.Items.Sum(i=>i.Count);','var used=WorldOperations.InventoryUsed(s);').replace('heading.text="CARGA  "+used+" / 8     "+s.Gold+" oro";','heading.text="OBJETOS "+used+" / "+WorldOperations.InventoryCapacity+" · MISIÓN "+WorldOperations.MissionUsed(s)+" · "+s.Gold+" oro";');p.write_text(s,encoding='utf-8')
p=root/'WorldExpansion03/WorldExpansionChapter.cs';s=p.read_text(encoding='utf-8-sig').replace('Necesitas un espacio para el mensaje. Bolsa: "+State.Items.Sum(i=>i.Count)+" / 8.','El mensaje usa la bolsa de misión. Objetos: "+WorldOperations.InventoryUsed(State)+" / "+WorldOperations.InventoryCapacity+".').replace('WorldOperations.CanAdd(State,1)?"Recibir mensaje"','WorldOperations.CanAdd(State,"frontier-dispatch",1)?"Recibir mensaje"').replace('if(!WorldOperations.CanAdd(State,1)){world.Close();','if(!WorldOperations.CanAdd(State,"frontier-dispatch",1)){world.Close();');p.write_text(s,encoding='utf-8')
print('64-unit backpack and separate bounded mission allowance implemented; save schema retained')
