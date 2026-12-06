using System.Collections.Generic;
using System.ComponentModel;
using Terraria.ModLoader.Config;
using Terraria.ID;

namespace SummonBuffManager.Common.Hud;

[BackgroundColor(73, 53, 42, 216)]
public sealed class BuffHudConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("General")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Enabled = true;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool NativeIntegration;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool QoTEquipmentCompatibility = true;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ExperimentalQoTLayout;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool NativeOrder;

    [Header("Grouping")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupTerraria = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupMods = true;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupOrdinaryAcrossMods;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupSummons;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupEquipment;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool SplitEquipment;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupPlaceables;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupCompanions = true;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool SplitCompanions;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool SplitPets;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupDebuffs;

    [Header("Appearance")]
    [DefaultValue(75)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    public int GroupOpacity = 75;

    [DefaultValue(75)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    public int TooltipOpacity = 75;

    [DefaultValue(100)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    public int IndividualOpacity = 100;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowOuterRuleBadges = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowInnerRuleBadges = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ColorCountersByRule = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowUsageHints = true;

    [Header("Rules")]
    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> ExcludedBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> SummonBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> EquipmentBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> ArmorBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> AccessoryBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> PlaceableBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> MountBuffs = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> PositiveBuffs = new();

    [Header("Custom")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool CustomEnabled;

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(CustomGroupNames.Default1)]
    public string CustomGroupName = CustomGroupNames.Default1;

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition CustomGroupIcon = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> CustomBuffs = new();

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Custom2Enabled;

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(CustomGroupNames.Default2)]
    public string Custom2GroupName = CustomGroupNames.Default2;

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition Custom2GroupIcon = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> Custom2Buffs = new();

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Custom3Enabled;

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(CustomGroupNames.Default3)]
    public string Custom3GroupName = CustomGroupNames.Default3;

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition Custom3GroupIcon = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> Custom3Buffs = new();

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool DebugMode;

    // The existing UI update consumes this once when content and player are ready.
    // Config loading/saving itself does not scan the content registry.
    internal bool RuleReviewPending = true;
    public override void OnChanged() => RuleReviewPending = true;

    internal GroupOptions Options => new(Enabled, GroupTerraria, GroupMods, GroupSummons,
        GroupEquipment, GroupDebuffs, NativeOrder, SplitEquipment, GroupPlaceables, CustomEnabled, GroupOrdinaryAcrossMods, SplitCompanions, SplitPets, GroupCompanions, Custom2Enabled, Custom3Enabled);

    internal List<BuffDefinition> CustomMembers(int id) => id switch { 2 => Custom2Buffs, 3 => Custom3Buffs, _ => CustomBuffs };
    internal string CustomName(int id) => id switch { 2 => Custom2GroupName, 3 => Custom3GroupName, _ => CustomGroupName };
    internal BuffDefinition CustomIcon(int id) => id switch { 2 => Custom2GroupIcon, 3 => Custom3GroupIcon, _ => CustomGroupIcon };
}
