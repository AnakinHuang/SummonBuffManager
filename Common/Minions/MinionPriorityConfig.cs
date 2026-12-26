using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common.Minions;

[BackgroundColor(73, 53, 42, 216)]
public sealed class MinionPriorityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Policy")]
    [DefaultValue(MinionPriorityScope.Both)]
    [BackgroundColor(101, 70, 50, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public MinionPriorityScope ApplicationScope = MinionPriorityScope.Both;

    // Read legacy keys only. Explicit new values win, even the default.
    private bool? legacyEnabled, legacyStaff, legacyCapacity;
    [JsonProperty("Enabled", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyEnabled { set => legacyEnabled = value; }
    [JsonProperty("HandleNewSummons", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyStaff { set => legacyStaff = value; }
    [JsonProperty("HandleCapacityDrop", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyCapacity { set => legacyCapacity = value; }

    [OnDeserializing]
    private void BeginScopeMigration(StreamingContext context)
    {
        ApplicationScope = MinionPriorityScopePolicy.Missing;
        legacyEnabled = legacyStaff = legacyCapacity = null;
    }

    [OnDeserialized]
    private void CompleteScopeMigration(StreamingContext context)
    {
        ApplicationScope = MinionPriorityScopePolicy.Resolve(ApplicationScope,
            legacyEnabled, legacyStaff, legacyCapacity);
        legacyEnabled = legacyStaff = legacyCapacity = null;
    }

    internal bool AppliesToNewSummons => MinionPriorityScopePolicy.Staff(ApplicationScope);
    internal bool AppliesToCapacityDrop => MinionPriorityScopePolicy.Capacity(ApplicationScope);
    internal bool PriorityEnabled => AppliesToNewSummons || AppliesToCapacityDrop;

    [Header("Priority")]
    [DefaultValue(MinionRemovalMode.FILO)]
    [JsonConverter(typeof(MinionRemovalModeJsonConverter))]
    [BackgroundColor(101, 70, 50, 224)]
    public MinionRemovalMode RemovalMode = MinionRemovalMode.FILO;

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> DropFirst = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> DropLast = new();

    [Header("Compatibility")]
    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> NativeOnly = new();

    [Header("Sentries")]
    [DefaultValue(MinionPriorityScope.Both)]
    [BackgroundColor(101, 70, 50, 224)]
    public MinionPriorityScope SentryApplicationScope = MinionPriorityScope.Both;

    [DefaultValue(MinionRemovalMode.FILO)]
    [JsonConverter(typeof(MinionRemovalModeJsonConverter))]
    [BackgroundColor(101, 70, 50, 224)]
    public MinionRemovalMode SentryRemovalMode = MinionRemovalMode.FILO;

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> SentryDropFirst = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> SentryDropLast = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> SentryNativeOnly = new();

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool DebugMode;

    internal static int Revision { get; private set; }

    public override void OnChanged() => Revision = unchecked(Revision + 1);
}
