using System.Collections.Generic;
using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common.Minions;

[BackgroundColor(73, 53, 42, 216)]
public sealed class MinionPriorityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Policy")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool Enabled = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool HandleNewSummons = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool HandleCapacityDrop = true;

    [DefaultValue(false)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool DebugMode;

    [Header("Priority")]
    [DefaultValue(MinionRemovalMode.FIFO)]
    [BackgroundColor(101, 70, 50, 224)]
    public MinionRemovalMode RemovalMode = MinionRemovalMode.FIFO;

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> DropFirst = new();

    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> DropLast = new();

    [Header("Compatibility")]
    [BackgroundColor(101, 70, 50, 224)]
    public List<ProjectileDefinition> NativeOnly = new();

    internal static int Revision { get; private set; }

    public override void OnChanged() => Revision = unchecked(Revision + 1);
}
