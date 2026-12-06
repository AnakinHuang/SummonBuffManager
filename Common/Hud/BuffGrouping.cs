using System;
using System.Collections.Generic;
using System.Linq;

namespace SummonBuffManager.Common.Hud;

// No Terraria dependency. Slots are snapshot identities, not cancellation targets.
internal enum BuffKind { Ordinary, Debuff, Summon, Equipment, Pet, LightPet, Mount, Banner, Unknown, Armor, Accessory, Placeable }
internal enum GroupKind { Debuff, Terraria, Mod, Summon, Equipment, Companions, Individual, Armor, Accessory, Placeable, Custom, Ordinary, Pets, Pet, LightPet, Mount }
[Flags]
internal enum RuleMark { None = 0, Corrected = 1, Rejected = 2 }
[Flags]
internal enum RuleProblem { None = 0, NotApplied = 1, Unresolved = 2 }
internal readonly record struct BuffEntry(int Slot, int Type, string Owner, BuffKind Kind, bool Excluded = false, bool InvalidEquipmentRule = false, RuleMark Mark = RuleMark.None, bool Custom = false, RuleProblem Problems = RuleProblem.None);
internal readonly record struct GroupOptions(bool Enabled, bool Terraria, bool Mods, bool Summon,
    bool Equipment, bool Debuff, bool NativeOrder, bool SplitEquipment = false, bool Placeables = false, bool CustomEnabled = false, bool OrdinaryAcrossMods = false, bool SplitCompanions = false, bool SplitPets = false, bool Companions = true);
internal readonly record struct GroupKey(GroupKind Kind, string Owner, int Type, int Slot);
internal sealed record BuffGroup(GroupKey Key, BuffEntry[] Children, int Anchor, bool IsDebuff, RuleMark Mark = RuleMark.None, string CustomName = "", int CustomIcon = 0)
{
    internal RuleProblem Problems
    {
        get
        {
            RuleProblem flags = RuleProblem.None;
            foreach (var entry in Children) flags |= entry.Problems;
            return flags;
        }
    }
}

// Evidence and policy are kept separate from Terraria metadata and drawing.
internal readonly record struct BuffEvidence(bool Known, bool Banner, bool NativeDebuff,
    bool Summon, bool Pet,
    bool LightPet, bool Mount, int ManualCount, BuffKind ManualKind, BuffKind? ReviewedDisplay = null);
internal readonly record struct BuffDecision(BuffKind Kind, string Reason, RuleMark Mark = RuleMark.None);

internal static class BuffClassification
{
    // An explicit subtype replaces the generic request, not competing explicit rules.
    internal static (int Count, BuffKind Kind) ManualCategory(bool positive, bool summon,
        bool equipment, bool mount, bool armor, bool accessory, bool placeable)
    {
        bool gear = equipment && !armor && !accessory;
        int count = (positive ? 1 : 0) + (summon ? 1 : 0) + (mount ? 1 : 0) +
            (armor ? 1 : 0) + (accessory ? 1 : 0) + (placeable ? 1 : 0) + (gear ? 1 : 0);
        BuffKind kind = positive ? BuffKind.Ordinary : summon ? BuffKind.Summon :
            gear ? BuffKind.Equipment : mount ? BuffKind.Mount : armor ? BuffKind.Armor :
            accessory ? BuffKind.Accessory : BuffKind.Placeable;
        return (count, kind);
    }

    // Independent presentation problem bits; do not change classification or
    // the existing aggregate badge marks/cancellation authority.
    internal static RuleProblem Problems(BuffDecision decision, bool invalidEquipment, bool exclusionOverridden)
    {
        RuleProblem result = exclusionOverridden ? RuleProblem.NotApplied : RuleProblem.None;
        if (decision.Mark == RuleMark.Rejected || invalidEquipment)
            result |= decision.Reason is "unknown-identity" or "manual-conflict" or "equipment-rule-needs-subtype"
                ? RuleProblem.Unresolved : RuleProblem.NotApplied;
        return result;
    }

    internal static bool IsEquipmentRuleIssue(BuffDecision d) =>
        d.Reason == "equipment-rule-needs-subtype" || d.Reason == "equipment-rule-mismatch";

    internal static BuffDecision Decide(BuffEvidence e)
    {
        var candidate = Classify(e);
        if (e.ManualCount > 0 && (!e.Known || e.Banner))
            return candidate with { Reason = e.Banner ? "native-banner-rule-rejected" : "unknown-identity", Mark = RuleMark.Rejected };
        bool rejected = candidate.Reason is "manual-conflict" or "equipment-rule-needs-subtype" or "equipment-rule-mismatch" or "manual-source-mismatch";
        if (rejected)
            return Classify(e with { ManualCount = 0 }) with { Reason = candidate.Reason, Mark = RuleMark.Rejected };
        if (e.ManualCount == 1 && candidate.Reason is ("manual-category" or "manual-equipment-resolved"))
            return candidate with { Mark = RuleMark.Corrected };
        return candidate;
    }

    private static BuffDecision Classify(BuffEvidence e)
    {
        if (!e.Known) return new(BuffKind.Unknown, "unknown-identity");
        if (e.Banner) return new(BuffKind.Banner, "native-banner");
        if (e.ManualCount > 1) return new(BuffKind.Unknown, "manual-conflict");
        // An explicit positive-display rule or source-reviewed exact content
        // identity may bypass the flag for display only, never cancellation.
        if (e.ManualCount == 1)
        {
            if (e.ManualKind == BuffKind.Equipment)
            {
                if (e.Pet || e.LightPet || e.Mount || e.ReviewedDisplay == BuffKind.Placeable)
                    return new(BuffKind.Unknown, "equipment-rule-mismatch");
                if (e.ReviewedDisplay is BuffKind.Armor or BuffKind.Accessory)
                    return new(e.ReviewedDisplay.Value, "manual-equipment-resolved");
                return new(BuffKind.Unknown, "equipment-rule-needs-subtype");
            }
            if (e.ManualKind is BuffKind.Armor or BuffKind.Accessory)
            {
                // Reject known contradictory origins, but permit a user's
                // explicit subtype assertion when provenance is unavailable.
                // A summon may itself be granted by gear.
                if (((e.ReviewedDisplay is BuffKind.Armor or BuffKind.Accessory) &&
                    e.ReviewedDisplay.Value != e.ManualKind) ||
                    e.ReviewedDisplay == BuffKind.Placeable || e.Pet || e.LightPet || e.Mount)
                    return new(BuffKind.Unknown, "equipment-rule-mismatch");
            }
            else
            {
                // Reject contradictory positive provenance; absence of evidence
                // is not a contradiction. Raw native Debuff alone is not proof
                // of semantic harm. Explicit rules remain display-only.
                bool companion = e.Pet || e.LightPet;
                bool reviewedSource = e.ReviewedDisplay is BuffKind.Armor or BuffKind.Accessory or BuffKind.Placeable or BuffKind.Summon or BuffKind.Mount or BuffKind.Pet or BuffKind.LightPet;
                if (companion || (e.Mount && e.ManualKind != BuffKind.Mount) ||
                    (reviewedSource && e.ReviewedDisplay != e.ManualKind) ||
                    (e.Summon && (e.ManualKind is BuffKind.Mount or BuffKind.Placeable)))
                    return new(BuffKind.Unknown, "manual-source-mismatch");
            }
            return new(e.ManualKind, "manual-category");
        }
        // Reviewed identities establish a functional display category, not
        // an artificial Unknown state for otherwise known native content.
        if (e.ReviewedDisplay is BuffKind reviewed && reviewed != BuffKind.Unknown && reviewed != BuffKind.Equipment)
            return new(reviewed, "reviewed-display-identity");
        if (e.NativeDebuff) return new(BuffKind.Debuff, "native-debuff");
        int count = (e.Summon ? 1 : 0) +
            (e.Pet ? 1 : 0) + (e.LightPet ? 1 : 0) + (e.Mount ? 1 : 0);
        if (count > 1) return new(BuffKind.Unknown, "ambiguous-category");
        if (e.Summon) return new(BuffKind.Summon, "summon-evidence");
        if (e.Pet) return new(BuffKind.Pet, "native-pet");
        if (e.LightPet) return new(BuffKind.LightPet, "native-light-pet");
        if (e.Mount) return new(BuffKind.Mount, "mount-registry");
        // A hidden timer is presentation metadata, not evidence of an
        // unknown category. Use the native positive owner fallback.
        return new(BuffKind.Ordinary, "native-positive-owner");
    }
}

internal static class BuffGrouping
{
    internal static BuffGroup[] Build(IEnumerable<BuffEntry> source, GroupOptions options)
    {
        var groups = new Dictionary<GroupKey, List<BuffEntry>>();
        var seen = new HashSet<int>();
        var valid = source.OrderBy(e => e.Slot)
            .Where(e => e.Slot >= 0 && e.Type > 0 && seen.Add(e.Slot)).ToArray();
        var duplicateTypes = valid.GroupBy(e => (e.Owner, e.Type))
            .Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        foreach (BuffEntry entry in valid)
        {
            // Unique effects retain their identity when native slots compact.
            // Ambiguous duplicate instances remain distinct by snapshot slot.
            GroupKey key = Key(entry, options, duplicateTypes.Contains((entry.Owner, entry.Type)));
            if (!groups.TryGetValue(key, out var children))
                groups.Add(key, children = new List<BuffEntry>());
            children.Add(entry);
        }

        var result = groups.Select(pair => new BuffGroup(pair.Key, pair.Value.ToArray(),
            pair.Value[0].Slot, pair.Value.Any(e => e.Kind == BuffKind.Debuff),
            pair.Value.Aggregate(RuleMark.None, (mark, entry) => mark | entry.Mark))).ToArray();
        Array.Sort(result, (a, b) => Compare(a, b, options));
        return result;
    }

    private static GroupKey Key(BuffEntry entry, GroupOptions o, bool duplicate)
    {
        var individual = new GroupKey(GroupKind.Individual, entry.Owner, entry.Type, duplicate ? entry.Slot : -1);
        if (!o.Enabled)
            return individual;
        if (o.CustomEnabled && entry.Custom)
            return new GroupKey(GroupKind.Custom, "", 0, -1);
        if (entry.Excluded)
            return individual;
        if (entry.Kind == BuffKind.Unknown)
            return individual;

        GroupKey Group(GroupKind kind, string owner = "") => new(kind, owner, 0, -1);
        GroupKey Owner() => string.IsNullOrEmpty(entry.Owner) ? individual :
            entry.Owner == "Terraria" ? (o.Terraria ? Group(GroupKind.Terraria) : individual) :
            (o.Mods ? Group(GroupKind.Mod, entry.Owner) : individual);

        GroupKind Companion(BuffKind kind) => !o.SplitCompanions ? GroupKind.Companions :
            kind == BuffKind.Mount ? GroupKind.Mount :
            !o.SplitPets ? GroupKind.Pets : kind == BuffKind.Pet ? GroupKind.Pet : GroupKind.LightPet;

        return entry.Kind switch
        {
            BuffKind.Debuff => o.Debuff ? Group(GroupKind.Debuff) : individual,
            BuffKind.Summon => o.Summon ? Group(GroupKind.Summon) : individual,
            BuffKind.Equipment => individual, // Legacy sentinel is never a display category.
            BuffKind.Armor => o.Equipment ? Group(o.SplitEquipment ? GroupKind.Armor : GroupKind.Equipment) : individual,
            BuffKind.Accessory => o.Equipment ? Group(o.SplitEquipment ? GroupKind.Accessory : GroupKind.Equipment) : individual,
            BuffKind.Placeable => o.Placeables ? Group(GroupKind.Placeable) : individual,
            BuffKind.Pet => o.Companions ? Group(Companion(entry.Kind)) : individual,
            BuffKind.LightPet => o.Companions ? Group(Companion(entry.Kind)) : individual,
            BuffKind.Mount => o.Companions ? Group(Companion(entry.Kind)) : individual,
            BuffKind.Banner => individual,
            BuffKind.Ordinary => o.OrdinaryAcrossMods && !string.IsNullOrEmpty(entry.Owner) ? Group(GroupKind.Ordinary) : Owner(),
            _ => individual
        };
    }

    // Stable semantic bands; functional groups with only native members precede owner groups.
    // Cross-owner-capable groups containing mod content retain their existing group band.
    // All standalone entries follow all groups; positive then warning entries.
    // A mixed custom group with a semantic debuff stays in the final warning band.
    private static int FunctionalRank(GroupKind kind) => kind switch
    {
        GroupKind.Summon => 0, GroupKind.Equipment => 1, GroupKind.Armor => 2,
        GroupKind.Accessory => 3, GroupKind.Placeable => 4, GroupKind.Companions => 5,
        GroupKind.Pets => 6, GroupKind.Pet => 7, GroupKind.LightPet => 8,
        GroupKind.Mount => 9, _ => -1
    };

    private static int Rank(BuffGroup group)
    {
        if (group.Key.Kind == GroupKind.Individual) return group.IsDebuff ? 103 : 102;
        if (group.IsDebuff) return group.Key.Kind == GroupKind.Debuff ? 101 : 100;
        if (group.Key.Kind == GroupKind.Terraria) return 0;
        int functional = FunctionalRank(group.Key.Kind);
        if (functional >= 0)
            return (group.Children.All(e => e.Owner == "Terraria") ? 1 : 41) + functional;
        return group.Key.Kind switch
        {
            GroupKind.Mod => 20,
            GroupKind.Ordinary => 40, GroupKind.Custom => 60, _ => 70
        };
    }

    private static int Compare(BuffGroup a, BuffGroup b, GroupOptions o)
    {
        if (o.Enabled && !o.NativeOrder)
        {
            int rank = Rank(a).CompareTo(Rank(b));
            if (rank != 0)
                return rank;
            if ((a.Key.Kind == GroupKind.Mod && b.Key.Kind == GroupKind.Mod) ||
                (a.Key.Kind == GroupKind.Individual && b.Key.Kind == GroupKind.Individual))
            {
                int owner = StringComparer.OrdinalIgnoreCase.Compare(a.Key.Owner, b.Key.Owner);
                if (owner == 0)
                    owner = StringComparer.Ordinal.Compare(a.Key.Owner, b.Key.Owner);
                if (owner != 0)
                    return owner;
                if (a.Key.Kind == GroupKind.Individual)
                {
                    int type = a.Key.Type.CompareTo(b.Key.Type);
                    if (type != 0) return type;
                }
            }
        }
        return a.Anchor.CompareTo(b.Anchor);
    }
}
