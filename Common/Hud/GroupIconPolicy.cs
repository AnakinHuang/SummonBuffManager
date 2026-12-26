namespace SummonBuffManager.Common.Hud;

// Pure display policy. No membership, input, or classification changes.
internal enum SemanticGroupIcon { None, World, Equipment, Armor, Accessory, Companions, Pets, Debuff, Summon, Placeable, Sentries }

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
        GroupKind.Summon or GroupKind.Minions => SemanticGroupIcon.Summon,
        GroupKind.Sentries => SemanticGroupIcon.Sentries,
        GroupKind.Placeable => SemanticGroupIcon.Placeable,
        _ => SemanticGroupIcon.None
    };

    internal static string[] AchievementKeys(SemanticGroupIcon icon) => icon switch
    {
        SemanticGroupIcon.Equipment => new[] { "SLAYER_OF_WORLDS" },
        SemanticGroupIcon.Armor => new[] { "MATCHING_ATTIRE" },
        SemanticGroupIcon.Accessory => new[] { "GET_TERRASPARK_BOOTS" },
        SemanticGroupIcon.Summon => new[] { "YOU_AND_WHAT_ARMY" },
        SemanticGroupIcon.Companions => new[] { "ALL_TOWN_SLIMES", "INTERDIMENSIONAL_RECYCLING", "PET_THE_PET" },
        SemanticGroupIcon.Pets => new[] { "INTERDIMENSIONAL_RECYCLING", "PET_THE_PET" },
        SemanticGroupIcon.Debuff => new[] { "LUCKY_BREAK" },
        // Hero of Etheria is registered under the event's progression key.
        SemanticGroupIcon.Sentries => new[] { "DEFEAT_OLD_ONES_ARMY_TIER3" },
        SemanticGroupIcon.Placeable => new[] { "BENCHED" },
        _ => System.Array.Empty<string>()
    };

    // Only evaluated during content load; invalid atlas frames do not win.
    internal static T FirstAvailable<T>(SemanticGroupIcon icon, System.Func<string, T> resolve, System.Func<T, bool> valid)
    {
        foreach (string key in AchievementKeys(icon))
        {
            T candidate = resolve(key);
            if (valid(candidate)) return candidate;
        }
        return default;
    }

    internal static int CustomGemIndex(int id) => id is >= 1 and <= 3 ? id : 0;

    // First native variation, sixteen frames, six game updates per frame.
    // No shared RNG, mutable animation state, or allocation.
    internal static int ZenithFrame(ulong gameTick) => (int)((gameTick / 6UL) % 16UL);
}
