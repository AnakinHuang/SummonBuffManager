namespace SummonBuffManager.Common.Hud;

// Pure display policy. No membership, input, or classification changes.
internal enum SemanticGroupIcon { None, World, Equipment, Armor, Accessory, Companions, Pets, Debuff, Summon, Placeable }

internal static class GroupIconPolicy
{
    internal static SemanticGroupIcon Semantic(GroupKind kind, bool useGems) => useGems ? SemanticGroupIcon.None : kind switch
    {
        GroupKind.Ordinary => SemanticGroupIcon.World,
        GroupKind.Equipment => SemanticGroupIcon.Equipment,
        GroupKind.Armor => SemanticGroupIcon.Armor,
        GroupKind.Accessory => SemanticGroupIcon.Accessory,
        GroupKind.Companions => SemanticGroupIcon.Companions,
        GroupKind.Pets => SemanticGroupIcon.Pets,
        GroupKind.Debuff => SemanticGroupIcon.Debuff,
        GroupKind.Summon => SemanticGroupIcon.Summon,
        GroupKind.Placeable => SemanticGroupIcon.Placeable,
        _ => SemanticGroupIcon.None
    };

    internal static int CustomGemIndex(int id) => id is >= 1 and <= 3 ? id : 0;

    // First native variation, sixteen frames, six game updates per frame.
    // No shared RNG, mutable animation state, or allocation.
    internal static int ZenithFrame(ulong gameTick) => (int)((gameTick / 6UL) % 16UL);
}
