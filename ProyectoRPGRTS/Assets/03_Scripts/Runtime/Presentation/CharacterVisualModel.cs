using UnityEngine;

namespace Aethernia
{
    public enum VisualEquipmentSlot { Clothing, Armour, Weapon, Staff, Accessory }
    public enum EquipmentStateSource { Weapon, Armour, Offhand, Helmet, Gloves, Boots, Accessory, Trinket }
    [System.Serializable] public sealed class EquipmentVisualBinding
    {
        public VisualEquipmentSlot Slot;
        public EquipmentStateSource Source;
        public string ItemId;
        public GameObject Visual;
    }
    // Equipment presentation only. Never changes inventory, damage or armour values.
    public sealed class CharacterVisualModel : MonoBehaviour
    {
        [SerializeField] private GameObject trainingSword;
        [SerializeField] private GameObject clothArmour;
        [SerializeField] private EquipmentVisualBinding[] bindings = System.Array.Empty<EquipmentVisualBinding>();
        [SerializeField] private Transform weaponAnchor;
        public Transform WeaponAnchor => weaponAnchor;
        public void ConfigureAnchor(Transform anchor) { weaponAnchor=anchor; }
        private HumanoidAnimationDriver animationDriver;
        [SerializeField] private bool combatEquipmentOnly;
        private bool combatPresentation;
        [SerializeField] private bool equipmentGripValidated;
        public bool UnsafeEquipmentSuppressed=>combatEquipmentOnly&&!equipmentGripValidated;
        public void ValidateEquipmentGrip(bool validated){equipmentGripValidated=validated;RefreshEquipment();}
        private string shownWeapon,shownArmour,shownOffhand,shownHelmet,shownGloves,shownBoots,shownAccessory,shownTrinket;
        private string Shown(EquipmentStateSource source)
        {
            switch(source)
            {
                case EquipmentStateSource.Weapon:return shownWeapon;
                case EquipmentStateSource.Armour:return shownArmour;
                case EquipmentStateSource.Offhand:return shownOffhand;
                case EquipmentStateSource.Helmet:return shownHelmet;
                case EquipmentStateSource.Gloves:return shownGloves;
                case EquipmentStateSource.Boots:return shownBoots;
                case EquipmentStateSource.Accessory:return shownAccessory;
                case EquipmentStateSource.Trinket:return shownTrinket;
                default:return "";
            }
        }
        private static bool CombatItem(EquipmentStateSource source)=>source==EquipmentStateSource.Weapon||source==EquipmentStateSource.Offhand;
        public bool ContextualEquipment=>combatEquipmentOnly;
        public void ConfigureContextualEquipment(bool value){combatEquipmentOnly=value;RefreshEquipment();}
        public void SetCombatPresentation(bool value){if(combatPresentation==value)return;combatPresentation=value;if(combatEquipmentOnly)RefreshEquipment();}
        private void RefreshEquipment()
        {
            var armed=(!combatEquipmentOnly||combatPresentation)&&!UnsafeEquipmentSuppressed;
            if(trainingSword!=null)trainingSword.SetActive(armed&&shownWeapon=="training-sword");
            if(clothArmour!=null)clothArmour.SetActive(shownArmour=="cloth");
            foreach(var binding in bindings)if(Owned(binding.Visual))
            {
                var visible=false;
                foreach(var alternative in bindings)
                    if(alternative.Visual==binding.Visual&&!string.IsNullOrEmpty(alternative.ItemId)&&
                        alternative.ItemId==Shown(alternative.Source)&&
                        (!CombatItem(alternative.Source)||armed)){visible=true;break;}
                binding.Visual.SetActive(visible);
            }
        }
        public bool AnyWeaponVisible
        {get{if(trainingSword!=null&&trainingSword.activeInHierarchy)return true;foreach(var b in bindings)if(CombatItem(b.Source)&&Owned(b.Visual)&&b.Visual.activeInHierarchy)return true;return false;}}
        public bool SwordVisible => trainingSword != null ? trainingSword.activeSelf : BindingVisible("training-sword");
        public bool ArmourVisible => clothArmour != null ? clothArmour.activeSelf : BindingVisible("cloth");
        public void Configure(GameObject sword, GameObject armour) { trainingSword = sword; clothArmour = armour; }
        public void ConfigureBindings(EquipmentVisualBinding[] value) { bindings = value ?? System.Array.Empty<EquipmentVisualBinding>(); }
        private bool Owned(GameObject view) => view != null && view != gameObject && view.transform.IsChildOf(transform);
        private bool BindingVisible(string id)
        { foreach (var binding in bindings) if (binding.ItemId == id && Owned(binding.Visual) && binding.Visual.activeSelf) return true; return false; }
        public void BindActor(ExplorationUnit actor)
        { animationDriver = GetComponent<HumanoidAnimationDriver>(); if (animationDriver != null) animationDriver.Bind(actor); }
        public void ApplyEquipment(PrototypeState state)
        {
            shownWeapon=ItemCatalog.Visual(state.Weapon);shownArmour=ItemCatalog.Visual(state.Armour);
            shownOffhand=ItemCatalog.Visual(state.Offhand);shownHelmet=ItemCatalog.Visual(state.Helmet);
            shownGloves=ItemCatalog.Visual(state.Gloves);shownBoots=ItemCatalog.Visual(state.Boots);
            shownAccessory=ItemCatalog.Visual(state.Accessory);shownTrinket=ItemCatalog.Visual(state.Trinket);
            RefreshEquipment();
            if (animationDriver != null) animationDriver.SetDefeated(state.Health <= 0);
        }
    }
}
