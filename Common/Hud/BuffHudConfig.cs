using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using Terraria.Localization;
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
    public bool ShowWelcomeMessage = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public bool Enabled = true;

    // Internal automatic-HUD gate; the player has one setting.
    internal bool NativeIntegration => Enabled;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    [TooltipArgs(NativeCompactPolicy.TrustedCatalogCommand)]
    [CustomModConfigItem(typeof(TrustedCatalogElement))]
    public bool TrustedHudHookAllowlist = true;

    [DefaultValue(HudCompatibilityMode.Default)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    [JsonConverter(typeof(HudCompatibilityModeConverter))]
    public HudCompatibilityMode CompatibilityMode = HudCompatibilityMode.Default;

    // Deserialization-only migration of the original two layout switches.
    // Never expose the legacy switches as native/LMC settings or save them.
    private bool? legacyCompatibility, legacyExperimental;
    [JsonProperty("QoTEquipmentCompatibility")]
    private bool? LegacyCompatibility { set => legacyCompatibility = value; }
    [JsonProperty("ExperimentalQoTLayout")]
    private bool? LegacyExperimental { set => legacyExperimental = value; }

    // Old configuration keys are read-only migration inputs, never UI fields.
    private bool? legacyNative, legacyTerraria, legacyMods, legacyAcross, legacyEquipment, legacySplitEquipment, legacyCompanions, legacySplitCompanions, legacySplitPets;
    [JsonProperty("NativeIntegration", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyNative { set => legacyNative = value; }
    [JsonProperty("GroupTerraria", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyTerraria { set => legacyTerraria = value; }
    [JsonProperty("GroupMods", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyMods { set => legacyMods = value; }
    [JsonProperty("GroupOrdinaryAcrossMods", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyAcross { set => legacyAcross = value; }
    [JsonProperty("GroupEquipment", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyEquipment { set => legacyEquipment = value; }
    [JsonProperty("SplitEquipment", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacySplitEquipment { set => legacySplitEquipment = value; }
    [JsonProperty("GroupCompanions", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyCompanions { set => legacyCompanions = value; }
    [JsonProperty("SplitCompanions", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacySplitCompanions { set => legacySplitCompanions = value; }
    [JsonProperty("SplitPets", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacySplitPets { set => legacySplitPets = value; }

    private bool? legacyOuterRules, legacyInnerRules, legacySummonRemoval, legacyGroupRemoval;
    [JsonProperty("ShowOuterRuleBadges", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyOuterRules { set => legacyOuterRules = value; }
    [JsonProperty("ShowInnerRuleBadges", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyInnerRules { set => legacyInnerRules = value; }
    [JsonProperty("ShowSummonRemovalBadges", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacySummonRemoval { set => legacySummonRemoval = value; }
    [JsonProperty("ShowGroupRemovalBadges", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyGroupRemoval { set => legacyGroupRemoval = value; }

    [OnDeserializing]
    private void BeginCompatibilityMigration(StreamingContext context)
    {
        CompatibilityMode = (HudCompatibilityMode)(-1);
        legacyCompatibility = legacyExperimental = null;
        Enabled = true;
        OrdinaryGrouping = HudGroupingPolicy.MissingOrdinary;
        legacySummons = null;
        SummonGrouping = HudGroupingPolicy.MissingSummon;
        EquipmentGrouping = HudGroupingPolicy.MissingEquipment;
        CompanionGrouping = HudGroupingPolicy.MissingCompanion;
        RuleBadges = HudGroupingPolicy.MissingRules;
        RemovalBadges = HudGroupingPolicy.MissingRemoval;
        legacyOuterRules = legacyInnerRules = legacySummonRemoval = legacyGroupRemoval = null;
        legacyNative = legacyTerraria = legacyMods = legacyAcross = legacyEquipment = legacySplitEquipment = legacyCompanions = legacySplitCompanions = legacySplitPets = null;
    }

    [OnDeserialized]
    private void MigrateCompatibility(StreamingContext context)
    {
        CompatibilityMode = NativeCompactPolicy.ResolveSavedMode(
            CompatibilityMode, legacyCompatibility, legacyExperimental);
        legacyCompatibility = legacyExperimental = null;
        Enabled = HudGroupingPolicy.HudEnabled(Enabled, legacyNative);
        OrdinaryGrouping = HudGroupingPolicy.ResolveOrdinary(OrdinaryGrouping, legacyTerraria, legacyMods, legacyAcross);
        SummonGrouping = HudGroupingPolicy.ResolveSummon(SummonGrouping, legacySummons);
        legacySummons = null;
        EquipmentGrouping = HudGroupingPolicy.ResolveEquipment(EquipmentGrouping, legacyEquipment, legacySplitEquipment);
        CompanionGrouping = HudGroupingPolicy.ResolveCompanion(CompanionGrouping, legacyCompanions, legacySplitCompanions, legacySplitPets);
        RuleBadges = HudGroupingPolicy.ResolveRules(RuleBadges, legacyOuterRules, legacyInnerRules);
        RemovalBadges = HudGroupingPolicy.ResolveRemoval(RemovalBadges, legacySummonRemoval, legacyGroupRemoval);
        legacyOuterRules = legacyInnerRules = legacySummonRemoval = legacyGroupRemoval = null;
        legacyNative = legacyTerraria = legacyMods = legacyAcross = legacyEquipment = legacySplitEquipment = legacyCompanions = legacySplitCompanions = legacySplitPets = null;
    }

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool NativeOrder;

    [Header("Grouping")]
    [DefaultValue(OrdinaryGroupingMode.BySource)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public OrdinaryGroupingMode OrdinaryGrouping = OrdinaryGroupingMode.BySource;

    private bool? legacySummons;
    [JsonProperty("GroupSummons", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacySummons { set => legacySummons = value; }

    [DefaultValue(SummonGroupingMode.Off)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public SummonGroupingMode SummonGrouping = SummonGroupingMode.Off;

    [DefaultValue(EquipmentGroupingMode.Off)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public EquipmentGroupingMode EquipmentGrouping = EquipmentGroupingMode.Off;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupPlaceables;

    [DefaultValue(CompanionGroupingMode.Combined)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public CompanionGroupingMode CompanionGrouping = CompanionGroupingMode.Combined;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool GroupDebuffs;

    [Header("Appearance")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool UseGemGroupIcons;

    [DefaultValue(75)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int GroupOpacity = 75;

    [DefaultValue(75)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int TooltipOpacity = 75;

    [DefaultValue(100)]
    [Range(10, 100)]
    [Increment(1)]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int IndividualOpacity = 100;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowHudConflictMarkers = true;

    [DefaultValue(RuleBadgeMode.Both)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public RuleBadgeMode RuleBadges = RuleBadgeMode.Both;

    [DefaultValue(RemovalBadgeMode.Both)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public RemovalBadgeMode RemovalBadges = RemovalBadgeMode.Both;

    [DefaultValue(RemovalBadgeMode.Both)]
    [BackgroundColor(101, 70, 50, 224)]
    public RemovalBadgeMode SentryRemovalBadges = RemovalBadgeMode.Both;

    internal bool ShowSentryRemovalBadges => HudGroupingPolicy.SummonRemoval(SentryRemovalBadges);
    internal bool ShowSentryGroupRemovalBadges => HudGroupingPolicy.GroupRemoval(SentryRemovalBadges);

    // Renderers consume independent effective flags, not additional settings.
    internal bool ShowOuterRuleBadges => HudGroupingPolicy.OuterRules(RuleBadges);
    internal bool ShowInnerRuleBadges => HudGroupingPolicy.InnerRules(RuleBadges);
    internal bool ShowSummonRemovalBadges => HudGroupingPolicy.SummonRemoval(RemovalBadges);
    internal bool ShowGroupRemovalBadges => HudGroupingPolicy.GroupRemoval(RemovalBadges);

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
    public List<BuffDefinition> SentryBuffs = new();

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

    // tML enumerates fields before properties. Keep Custom and Diagnostics
    // together as properties so localized name getters stay in their section.
    private string customGroupName = "", custom2GroupName = "", custom3GroupName = "";
    private static string LocalizedCustomName(int id)
    {
        const string key = "Mods.SummonBuffManager.Hud.Custom";
        string name = Language.GetTextValue(key, id);
        return name == key ? "Custom Group " + id : name;
    }

    [Header("Custom")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool CustomEnabled { get; set; }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue("")]
    [CustomModConfigItem(typeof(CustomTitleNameElement))]
    public string CustomGroupName
    {
        get => CustomGroupNames.EditText(1, customGroupName, LocalizedCustomName(1));
        set => customGroupName = CustomGroupNames.Stored(1, value);
    }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(typeof(Color), "110, 168, 255, 255")]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(CustomTitleColorElement))]
    public Color CustomGroupColor { get; set; } = new(110, 168, 255);

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition CustomGroupIcon { get; set; } = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> CustomBuffs { get; set; } = new();

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Custom2Enabled { get; set; }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue("")]
    [CustomModConfigItem(typeof(CustomTitleNameElement))]
    public string Custom2GroupName
    {
        get => CustomGroupNames.EditText(2, custom2GroupName, LocalizedCustomName(2));
        set => custom2GroupName = CustomGroupNames.Stored(2, value);
    }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(typeof(Color), "133, 214, 140, 255")]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(CustomTitleColorElement))]
    public Color Custom2GroupColor { get; set; } = new(133, 214, 140);

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition Custom2GroupIcon { get; set; } = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> Custom2Buffs { get; set; } = new();

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Custom3Enabled { get; set; }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue("")]
    [CustomModConfigItem(typeof(CustomTitleNameElement))]
    public string Custom3GroupName
    {
        get => CustomGroupNames.EditText(3, custom3GroupName, LocalizedCustomName(3));
        set => custom3GroupName = CustomGroupNames.Stored(3, value);
    }

    [BackgroundColor(101, 70, 50, 224)]
    [DefaultValue(typeof(Color), "246, 215, 91, 255")]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(CustomTitleColorElement))]
    public Color Custom3GroupColor { get; set; } = new(246, 215, 91);

    [BackgroundColor(101, 70, 50, 224)]
    public BuffDefinition Custom3GroupIcon { get; set; } = new("Terraria", "None");

    [BackgroundColor(101, 70, 50, 224)]
    public List<BuffDefinition> Custom3Buffs { get; set; } = new();

    // Keep this property after Custom: tML enumerates fields before properties.
    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowStatusBuff { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool ShowSourceMod { get; set; } = true;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool DebugMode { get; set; }

    // The existing UI update consumes this once when content and player are ready.
    // Config loading/saving itself does not scan the content registry.
    internal bool RuleReviewPending = true;
    public override void OnChanged() => RuleReviewPending = true;

    internal GroupOptions Options => new(Enabled,
        HudGroupingPolicy.Vanilla(OrdinaryGrouping), HudGroupingPolicy.Mods(OrdinaryGrouping),
        SummonGrouping is SummonGroupingMode.Combined or SummonGroupingMode.Separate, HudGroupingPolicy.Equipment(EquipmentGrouping), GroupDebuffs, NativeOrder,
        SplitSummons: SummonGrouping == SummonGroupingMode.Separate,
        SplitEquipment: EquipmentGrouping == EquipmentGroupingMode.Separate,
        Placeables: GroupPlaceables, CustomEnabled: CustomEnabled,
        OrdinaryAcrossMods: OrdinaryGrouping == OrdinaryGroupingMode.Combined,
        SplitCompanions: CompanionGrouping == CompanionGroupingMode.Pets,
        Companions: HudGroupingPolicy.Companions(CompanionGrouping),
        Custom2Enabled: Custom2Enabled, Custom3Enabled: Custom3Enabled);

    internal List<BuffDefinition> CustomMembers(int id) => id switch { 2 => Custom2Buffs, 3 => Custom3Buffs, _ => CustomBuffs };
    internal string CustomName(int id) => id switch { 2 => Custom2GroupName, 3 => Custom3GroupName, _ => CustomGroupName };
    internal Color CustomColor(int id) => id switch { 2 => Custom2GroupColor, 3 => Custom3GroupColor, _ => CustomGroupColor };
    internal string CustomCaption(int id, string name) =>
        CustomGroupNames.Caption(id, name, LocalizedCustomName(id), CustomColorHex(id));

    internal string CustomColorHex(int id)
    {
        Color color = CustomColor(id);
        return $"{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    internal BuffDefinition CustomIcon(int id) => id switch { 2 => Custom2GroupIcon, 3 => Custom3GroupIcon, _ => CustomGroupIcon };
}

// Field-local serialization compatibility. Obsolete enum names remain readable
// but are not public enum values, native/LMC choices or newly serialized names.
public sealed class HudCompatibilityModeConverter : JsonConverter
{
    public override bool CanConvert(System.Type objectType) => objectType == typeof(HudCompatibilityMode);

    public override object ReadJson(JsonReader reader, System.Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String || reader.TokenType == JsonToken.Integer)
            return NativeCompactPolicy.ParseSavedMode(System.Convert.ToString(reader.Value, System.Globalization.CultureInfo.InvariantCulture));
        // Consume an invalid composite value so the remaining config is readable.
        reader.Skip();
        return HudCompatibilityMode.Default;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) =>
        writer.WriteValue(NativeCompactPolicy.NormalizeMode((HudCompatibilityMode)value).ToString());
}
