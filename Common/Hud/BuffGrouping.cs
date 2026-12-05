using System;
using System.Collections.Generic;
using System.Linq;

namespace SummonBuffManager.Common.Hud;

// No Terraria dependency. Slots are snapshot identities, not cancellation targets.
internal enum BuffKind { Ordinary, Debuff, Summon, Equipment, Pet, LightPet, Mount, Banner, Unknown }
internal enum GroupKind { Debuff, Terraria, Mod, Summon, Equipment, Companions, Individual }
internal readonly record struct BuffEntry(int Slot, int Type, string Owner, BuffKind Kind, bool Excluded = false);
internal readonly record struct GroupOptions(bool Enabled, bool Terraria, bool Mods, bool Summon,
    bool Equipment, bool Pet, bool LightPet, bool Mount, bool Debuff, bool Banner, bool NativeOrder);
internal readonly record struct GroupKey(GroupKind Kind, string Owner, int Type, int Slot);
internal sealed record BuffGroup(GroupKey Key, BuffEntry[] Children, int Anchor, bool IsDebuff);

internal static class BuffGrouping
{
    internal static BuffGroup[] Build(IEnumerable<BuffEntry> source, GroupOptions options)
    {
        var groups = new Dictionary<GroupKey, List<BuffEntry>>();
        var seen = new HashSet<int>();
        foreach (BuffEntry entry in source.OrderBy(e => e.Slot))
        {
            if (entry.Slot < 0 || entry.Type <= 0 || !seen.Add(entry.Slot))
                continue;
            GroupKey key = Key(entry, options);
            if (!groups.TryGetValue(key, out var children))
                groups.Add(key, children = new List<BuffEntry>());
            children.Add(entry);
        }

        var result = groups.Select(pair => new BuffGroup(pair.Key, pair.Value.ToArray(),
            pair.Value[0].Slot, pair.Value[0].Kind == BuffKind.Debuff)).ToArray();
        Array.Sort(result, (a, b) => Compare(a, b, options));
        return result;
    }

    private static GroupKey Key(BuffEntry entry, GroupOptions o)
    {
        var individual = new GroupKey(GroupKind.Individual, entry.Owner, entry.Type, entry.Slot);
        if (!o.Enabled || entry.Excluded || entry.Kind == BuffKind.Unknown)
            return individual;

        GroupKey Group(GroupKind kind, string owner = "") => new(kind, owner, 0, -1);
        GroupKey Owner() => string.IsNullOrEmpty(entry.Owner) ? individual :
            entry.Owner == "Terraria" ? (o.Terraria ? Group(GroupKind.Terraria) : individual) :
            (o.Mods ? Group(GroupKind.Mod, entry.Owner) : individual);

        return entry.Kind switch
        {
            BuffKind.Debuff => o.Debuff ? Group(GroupKind.Debuff) : individual,
            BuffKind.Summon => o.Summon ? Group(GroupKind.Summon) : individual,
            BuffKind.Equipment => o.Equipment ? Group(GroupKind.Equipment) : individual,
            BuffKind.Pet => o.Pet ? Group(GroupKind.Companions) : individual,
            BuffKind.LightPet => o.LightPet ? Group(GroupKind.Companions) : individual,
            BuffKind.Mount => o.Mount ? Group(GroupKind.Companions) : individual,
            BuffKind.Banner => o.Banner ? Owner() : individual,
            BuffKind.Ordinary => Owner(),
            _ => individual
        };
    }

    private static int Rank(BuffGroup group) => group.IsDebuff ? 0 : group.Key.Kind switch
    {
        GroupKind.Terraria => 1, GroupKind.Mod => 2, GroupKind.Summon => 3,
        GroupKind.Equipment => 4, GroupKind.Companions => 5, _ => 6
    };

    private static int Compare(BuffGroup a, BuffGroup b, GroupOptions o)
    {
        if (o.Enabled && !o.NativeOrder)
        {
            int rank = Rank(a).CompareTo(Rank(b));
            if (rank != 0)
                return rank;
            if (a.Key.Kind == GroupKind.Mod && b.Key.Kind == GroupKind.Mod)
            {
                int owner = StringComparer.OrdinalIgnoreCase.Compare(a.Key.Owner, b.Key.Owner);
                if (owner == 0)
                    owner = StringComparer.Ordinal.Compare(a.Key.Owner, b.Key.Owner);
                if (owner != 0)
                    return owner;
            }
        }
        return a.Anchor.CompareTo(b.Anchor);
    }
}
