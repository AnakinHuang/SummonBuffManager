using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SummonBuffManager.Common.Hud;

// No Terraria dependency. Slots are snapshot identities, not cancellation targets.
internal enum BuffKind { Ordinary, Debuff, Summon, Equipment, Pet, LightPet, Mount, Banner, Unknown, Armor, Accessory, Placeable, Sentry }
internal enum GroupKind { Debuff, Terraria, Mod, Summon, Equipment, Companions, Individual, Armor, Accessory, Placeable, Custom, Ordinary, Pets, Status, Minions, Sentries }
[Flags]
internal enum RuleMark { None = 0, Corrected = 1, Rejected = 2 }
[Flags]
internal enum RuleProblem { None = 0, NotApplied = 1, Unresolved = 2 }
internal readonly record struct BuffEntry(int Slot, int Type, string Owner, BuffKind Kind, bool Excluded = false, bool InvalidEquipmentRule = false, RuleMark Mark = RuleMark.None, int CustomMask = 0, RuleProblem Problems = RuleProblem.None, bool ManualCategoryResolved = false, bool StatusBuff = false, StatusPlacement Placement = default, string StatusName = "")
{
    internal bool SentryBody => Kind == BuffKind.Sentry && Type < 0;
}
// Optional positional arguments: missing/null index means no preference.
internal readonly record struct StatusPlacement(bool PinToTop, int? PreferredIndex)
{
    internal static bool TryParse(object[] args, out StatusPlacement placement, out bool useStatusPanel)
    {
        placement = default;
        useStatusPanel = true;
        if (args == null || args.Length < 3 || args.Length > 6) return false;
        bool pin = false;
        int? index = null;
        if (args.Length >= 4)
        {
            if (args[3] is not bool requestedPin) return false;
            pin = requestedPin;
        }
        if (args.Length >= 5 && args[4] != null)
        {
            if (args[4] is not int requestedIndex || requestedIndex < 0) return false;
            index = requestedIndex;
        }
        if (args.Length == 6)
        {
            if (args[5] is not bool requestedPanel) return false;
            useStatusPanel = requestedPanel;
        }
        placement = new(pin, index);
        return true;
    }
}
// Public native/LMC selectors; legacy Boolean combinations are migration inputs only.
public enum OrdinaryGroupingMode { BySource = 0, VanillaOnly = 1, ModsOnly = 2, Combined = 3, Off = 4 }
public enum SummonGroupingMode { Combined = 0, Separate = 1, Off = 2 }
public enum EquipmentGroupingMode { Combined = 0, Separate = 1, Off = 2 }
public enum CompanionGroupingMode { Combined = 0, Pets = 1, Off = 2 }

public enum RuleBadgeMode { Both = 0, HudOnly = 1, MembersOnly = 2, Off = 3 }
public enum RemovalBadgeMode { Both = 0, SummonsOnly = 1, GroupsOnly = 2, Off = 3 }

internal static class HudGroupingPolicy
{
    internal const OrdinaryGroupingMode MissingOrdinary = (OrdinaryGroupingMode)int.MinValue;
    internal const SummonGroupingMode MissingSummon = (SummonGroupingMode)int.MinValue;
    internal static SummonGroupingMode ResolveSummon(SummonGroupingMode saved, bool? enabled) =>
        saved == MissingSummon ? enabled == true ? SummonGroupingMode.Combined : SummonGroupingMode.Off :
        saved is SummonGroupingMode.Combined or SummonGroupingMode.Separate ? saved : SummonGroupingMode.Off;

    internal const EquipmentGroupingMode MissingEquipment = (EquipmentGroupingMode)int.MinValue;
    internal const CompanionGroupingMode MissingCompanion = (CompanionGroupingMode)int.MinValue;

    internal const RuleBadgeMode MissingRules = (RuleBadgeMode)int.MinValue;
    internal const RemovalBadgeMode MissingRemoval = (RemovalBadgeMode)int.MinValue;

    internal static bool OuterRules(RuleBadgeMode mode) => mode is RuleBadgeMode.Both or RuleBadgeMode.HudOnly;
    internal static bool InnerRules(RuleBadgeMode mode) => mode is RuleBadgeMode.Both or RuleBadgeMode.MembersOnly;
    internal static bool SummonRemoval(RemovalBadgeMode mode) => mode is RemovalBadgeMode.Both or RemovalBadgeMode.SummonsOnly;
    internal static bool GroupRemoval(RemovalBadgeMode mode) => mode is RemovalBadgeMode.Both or RemovalBadgeMode.GroupsOnly;

    internal static RuleBadgeMode ResolveRules(RuleBadgeMode saved, bool? outer, bool? inner)
    {
        if (saved != MissingRules)
            return saved is RuleBadgeMode.Both or RuleBadgeMode.HudOnly or RuleBadgeMode.MembersOnly or RuleBadgeMode.Off
                ? saved : RuleBadgeMode.Off;
        return (outer ?? true, inner ?? true) switch
        {
            (true, true) => RuleBadgeMode.Both,
            (true, false) => RuleBadgeMode.HudOnly,
            (false, true) => RuleBadgeMode.MembersOnly,
            _ => RuleBadgeMode.Off
        };
    }

    internal static RemovalBadgeMode ResolveRemoval(RemovalBadgeMode saved, bool? summons, bool? groups)
    {
        if (saved != MissingRemoval)
            return saved is RemovalBadgeMode.Both or RemovalBadgeMode.SummonsOnly or RemovalBadgeMode.GroupsOnly or RemovalBadgeMode.Off
                ? saved : RemovalBadgeMode.Off;
        return (summons ?? true, groups ?? true) switch
        {
            (true, true) => RemovalBadgeMode.Both,
            (true, false) => RemovalBadgeMode.SummonsOnly,
            (false, true) => RemovalBadgeMode.GroupsOnly,
            _ => RemovalBadgeMode.Off
        };
    }

    // An omitted legacy false NativeIntegration is indistinguishable from
    // the old default. Adopt the new on default, but honor explicit false.
    internal static bool HudEnabled(bool enabled, bool? legacyNative) => enabled && legacyNative != false;
    internal static bool Vanilla(OrdinaryGroupingMode mode) =>
        mode is OrdinaryGroupingMode.BySource or OrdinaryGroupingMode.VanillaOnly;
    internal static bool Mods(OrdinaryGroupingMode mode) =>
        mode is OrdinaryGroupingMode.BySource or OrdinaryGroupingMode.ModsOnly;
    internal static bool Equipment(EquipmentGroupingMode mode) =>
        mode is EquipmentGroupingMode.Combined or EquipmentGroupingMode.Separate;
    internal static bool Companions(CompanionGroupingMode mode) =>
        mode is CompanionGroupingMode.Combined or CompanionGroupingMode.Pets;

    internal static OrdinaryGroupingMode ResolveOrdinary(OrdinaryGroupingMode saved, bool? vanilla, bool? mods, bool? across)
    {
        if (saved != MissingOrdinary)
            return saved is OrdinaryGroupingMode.BySource or OrdinaryGroupingMode.VanillaOnly or
                OrdinaryGroupingMode.ModsOnly or OrdinaryGroupingMode.Combined or OrdinaryGroupingMode.Off
                ? saved : OrdinaryGroupingMode.Off;
        if (across == true) return OrdinaryGroupingMode.Combined;
        return (vanilla ?? true, mods ?? true) switch
        {
            (true, true) => OrdinaryGroupingMode.BySource,
            (true, false) => OrdinaryGroupingMode.VanillaOnly,
            (false, true) => OrdinaryGroupingMode.ModsOnly,
            _ => OrdinaryGroupingMode.Off
        };
    }

    internal static EquipmentGroupingMode ResolveEquipment(EquipmentGroupingMode saved, bool? enabled, bool? split)
    {
        if (saved != MissingEquipment)
            return saved is EquipmentGroupingMode.Combined or EquipmentGroupingMode.Separate or EquipmentGroupingMode.Off
                ? saved : EquipmentGroupingMode.Off;
        if (enabled != true) return EquipmentGroupingMode.Off;
        return split == true ? EquipmentGroupingMode.Separate : EquipmentGroupingMode.Combined;
    }

    internal static CompanionGroupingMode ResolveCompanion(CompanionGroupingMode saved, bool? enabled, bool? split, bool? pets)
    {
        if (saved != MissingCompanion)
            return saved is CompanionGroupingMode.Combined or CompanionGroupingMode.Pets or CompanionGroupingMode.Off
                ? saved : CompanionGroupingMode.Off;
        if (enabled == false) return CompanionGroupingMode.Off;
        if (split != true) return CompanionGroupingMode.Combined;
        return pets == true ? CompanionGroupingMode.Off : CompanionGroupingMode.Pets;
    }
}

internal readonly record struct GroupOptions(bool Enabled, bool Terraria, bool Mods, bool Summon,
    bool Equipment, bool Debuff, bool NativeOrder, bool SplitEquipment = false, bool Placeables = false, bool CustomEnabled = false, bool OrdinaryAcrossMods = false, bool SplitCompanions = false, bool Companions = true, bool Custom2Enabled = false, bool Custom3Enabled = false, bool SplitSummons = false)
{
    internal int EnabledCustomMask => (CustomEnabled ? 1 : 0) | (Custom2Enabled ? 2 : 0) | (Custom3Enabled ? 4 : 0);
}
internal readonly record struct GroupKey(GroupKind Kind, string Owner, int Type, int Slot);
internal sealed record BuffGroup(GroupKey Key, BuffEntry[] Children, int Anchor, bool IsDebuff, RuleMark Mark = RuleMark.None, string CustomName = "", int CustomIcon = 0, string CustomColorHex = "")
{
    internal bool IsSummon => Key.Kind is GroupKind.Summon or GroupKind.Minions or GroupKind.Sentries;
    internal RuleProblem Problems
    {
        get
        {
            RuleProblem flags = RuleProblem.None;
            foreach (var entry in Children) flags |= RulePresentation.NormalizeProblems(entry.Mark, entry.Problems);
            return flags;
        }
    }
}

// The same outcome model feeds every presentation surface. Successful
// resolution is independent of two failure reasons; a failed rule is
// never painted as a successful one merely because its reason is unresolved.
internal static class RulePresentation
{
    internal static RuleProblem NormalizeProblems(RuleMark mark, RuleProblem problems) =>
        problems == RuleProblem.None && (mark & RuleMark.Rejected) != 0 ? RuleProblem.NotApplied : problems;

    internal static RuleMark NormalizeMark(RuleMark mark, RuleProblem problems) =>
        NormalizeProblems(mark, problems) != RuleProblem.None ? mark | RuleMark.Rejected : mark;

    // Classification success and display placement are different decisions.
    // A valid lower-priority typed rule may still lose its requested group.
    internal static bool PlacementMasked(BuffEntry entry, GroupOptions options) =>
        options.Enabled && entry.ManualCategoryResolved &&
        (CustomGroupPolicy.Selected(entry.CustomMask, options) != 0 || entry.Excluded);

    internal static BuffEntry ResolveEntry(BuffEntry entry, GroupOptions options)
    {
        if (options.Enabled && entry.StatusBuff)
            return entry with { Kind = BuffKind.Unknown, Excluded = false, InvalidEquipmentRule = false,
                Mark = RuleMark.None, CustomMask = 0, Problems = RuleProblem.None, ManualCategoryResolved = false };
        var problems = NormalizeProblems(entry.Mark, entry.Problems);
        if (CustomGroupPolicy.OverridesRule(entry.CustomMask, entry.Excluded, options) ||
            PlacementMasked(entry, options))
            problems |= RuleProblem.NotApplied;
        return entry with { Problems = problems, Mark = NormalizeMark(entry.Mark, problems) };
    }

    // Group tooltip names have their own identity palette, not the status
    // heading or optional counter tint. Semantic debuffs remain red.
    internal static string GroupCaptionHex(bool semanticDebuff) => semanticDebuff ? "FF9696" : "FFFFFF";

    internal static (string Text, string Hex)[] HeadingParts(RuleMark mark, RuleProblem problems, Func<string, string> localize)
    {
        const string red = "FF6E6E", amber = "F0A66E";
        return NormalizeProblems(mark, problems) switch
        {
            RuleProblem.NotApplied | RuleProblem.Unresolved =>
                new[] { ("［" + localize("RuleRejected"), red), (" / " + localize("RuleUnresolvedShort") + "］", amber) },
            RuleProblem.NotApplied => new[] { ("［" + localize("RuleRejected") + "］", red) },
            RuleProblem.Unresolved => new[] { ("［" + localize("RuleUnresolved") + "］", red) },
            _ when (mark & RuleMark.Corrected) != 0 => new[] { ("［" + localize("RuleCorrected") + "］", amber) },
            _ => Array.Empty<(string, string)>()
        };
    }

    internal static (string Heading, string Explanation) Text(RuleMark mark, RuleProblem problems, Func<string, string> localize)
    {
        var parts = HeadingParts(mark, problems, localize);
        return (Markup(parts), Explanation(mark, problems, localize));
    }

    internal static string Markup((string Text, string Hex)[] parts) =>
        string.Concat(parts.Select(p => "[c/" + p.Hex + ":" + p.Text + "]"));

    internal static string Explanation(RuleMark mark, RuleProblem problems, Func<string, string> localize)
    {
        string key = NormalizeProblems(mark, problems) switch
        {
            RuleProblem.NotApplied | RuleProblem.Unresolved => "RuleBothProblemsBody",
            RuleProblem.NotApplied => "RuleRejectedBody",
            RuleProblem.Unresolved => "RuleUnresolvedBody",
            _ when (mark & RuleMark.Corrected) != 0 => "RuleCorrectedBody",
            _ => ""
        };
        return key.Length == 0 ? "" : localize(key) + "\n";
    }
}

// The stored field for group 1 is intentionally compatible with older configs.
internal static class CustomGroupNames
{
    internal const string Default1 = "[c/6EA8FF:Custom Group 1]";
    internal const string Default2 = "[c/85D68C:Custom Group 2]";
    internal const string Default3 = "[c/F6D75B:Custom Group 3]";
    internal static string Default(int id) => id switch { 2 => Default2, 3 => Default3, _ => Default1 };
    private static string Color(int id) => id switch { 2 => "85D68C", 3 => "F6D75B", _ => "6EA8FF" };
    private static readonly Regex NameTokens = new(@"\[c/[0-9a-fA-F]{6}:[^\[\]\r\n]+\]|[\[\]]", RegexOptions.Compiled);
    private static readonly Regex ColorTags = new(@"\[c/[0-9a-fA-F]{6}:[^\[\]\r\n]+\]", RegexOptions.Compiled);
    private static readonly Regex HexColor = new(@"\A[0-9a-fA-F]{6}\z", RegexOptions.Compiled);

    // Empty is the language-neutral stored default. Recognize the legacy
    // rich English default and both shipped languages' default names.
    internal static string Stored(int id, string saved)
    {
        string value = saved?.Trim() ?? "";
        string en = "Custom Group " + id, zh = "自定义合集" + id;
        if (value.Length == 0 || value == Default(id) || value == en || value == zh ||
            value == "[c/" + Color(id) + ":" + zh + "]" ||
            (id == 1 && value == "Custom Group")) return "";
        return saved;
    }

    internal static string EditText(int id, string saved, string localized) =>
        Stored(id, saved).Length == 0 ? localized : saved;

    internal static string Caption(int id, string saved, string localized, string palette = null)
    {
        bool hasPalette = palette != null && HexColor.IsMatch(palette);
        string hex = hasPalette ? palette.ToUpperInvariant() : Color(id);
        string Paint(string value) => value.Length == 0 ? "" : "[c/" + hex + ":" + value + "]";
        if (Stored(id, saved).Length == 0) return Paint(localized);

        // Preserve complete native color tags. Other markup stays literal.
        string safe = NameTokens.Replace(saved.Replace('\r', ' ').Replace('\n', ' ').Trim(),
            token => token.Value == "[" ? "［" : token.Value == "]" ? "］" : token.Value);
        if (!hasPalette) return safe;
        int start = 0;
        var parts = new List<string>();
        foreach (Match tag in ColorTags.Matches(safe))
        {
            parts.Add(Paint(safe.Substring(start, tag.Index - start)));
            parts.Add(tag.Value);
            start = tag.Index + tag.Length;
        }
        parts.Add(Paint(safe.Substring(start)));
        return string.Concat(parts);
    }
}

internal static class CustomGroupPolicy
{
    internal static int Selected(int membership, GroupOptions options)
    {
        int active = options.Enabled ? membership & options.EnabledCustomMask : 0;
        return (active & 1) != 0 ? 1 : (active & 2) != 0 ? 2 : (active & 4) != 0 ? 3 : 0;
    }

    internal static bool OverridesRule(int membership, bool excluded, GroupOptions options)
    {
        int active = options.Enabled ? membership & options.EnabledCustomMask : 0;
        return active != 0 && (excluded || (active & (active - 1)) != 0);
    }
}

// Evidence and policy are kept separate from Terraria metadata and drawing.
internal readonly record struct BuffEvidence(bool Known, bool Banner, bool NativeDebuff,
    bool Summon, bool Pet,
    bool LightPet, bool Mount, int ManualCount, BuffKind ManualKind, BuffKind? ReviewedDisplay = null);
internal readonly record struct BuffDecision(BuffKind Kind, string Reason, RuleMark Mark = RuleMark.None);

internal static class BuffClassification
{
    internal static bool ZenithArmorStatus(string identity) => identity is
        "ProjectZenith.Buffs.ZenithWard" or "ProjectZenith.Buffs.ZenithDodge" or
        "ProjectZenith.Buffs.ZenithGrace" or "ProjectZenith.Buffs.ZenithApparition" or
        "ProjectZenith.Buffs.RiftCooldown";

    // Only exact, reviewed producer identities. The native flags are checked
    // separately, before caching these display hints in BuffSnapshot.
    internal static BuffKind? CrossoverStatus(string mod, string version, string identity) =>
        (mod, version, identity) switch
        {
            ("ThoriumMod", "1.7.3.0", "ThoriumMod.Buffs.ValadiumSetBuff" or
                "ThoriumMod.Buffs.DepthDiverAura" or
                "ThoriumMod.Buffs.Healer.TemplarSetBuff") => BuffKind.Armor,
            ("ThoriumMod", "1.7.3.0", "ThoriumMod.Buffs.AquaticAptitude" or
                "ThoriumMod.Buffs.TerrariumDefenderBuff" or
                "ThoriumMod.Buffs.Healer.ProtectiveEnergy") => BuffKind.Accessory,
            // The medallion grants this companion without a summon staff.
            ("FargowiltasSouls", "2.0.0.9",
                "FargowiltasSouls.Content.Patreon.Catsounds.KingSlimeMinionBuff") => BuffKind.Accessory,
            // PrimeStaff declares a zero-slot primary projectile. Do not infer
            // slot cost or dismissal authority from this presentation rule.
            ("FargowiltasSouls", "2.0.0.9",
                "FargowiltasSouls.Content.Patreon.Purified.PrimeMinionBuff") => BuffKind.Summon,
            _ => null
        };

    // An explicit subtype replaces the generic request, not competing explicit rules.
    internal static (int Count, BuffKind Kind) ManualCategory(bool positive, bool summon,
        bool equipment, bool mount, bool armor, bool accessory, bool placeable, bool sentry = false)
    {
        bool gear = equipment && !armor && !accessory;
        int count = (positive ? 1 : 0) + (summon ? 1 : 0) + (mount ? 1 : 0) +
            (armor ? 1 : 0) + (accessory ? 1 : 0) + (placeable ? 1 : 0) + (gear ? 1 : 0) + (sentry ? 1 : 0);
        BuffKind kind = positive ? BuffKind.Ordinary : summon ? BuffKind.Summon :
            gear ? BuffKind.Equipment : mount ? BuffKind.Mount : armor ? BuffKind.Armor :
            accessory ? BuffKind.Accessory : sentry ? BuffKind.Sentry : BuffKind.Placeable;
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
                bool reviewedSource = e.ReviewedDisplay is BuffKind.Armor or BuffKind.Accessory or BuffKind.Placeable or BuffKind.Summon or BuffKind.Sentry or BuffKind.Mount or BuffKind.Pet or BuffKind.LightPet;
                if (companion || (e.Mount && e.ManualKind != BuffKind.Mount) ||
                    (reviewedSource && e.ReviewedDisplay != e.ManualKind) ||
                    (e.Summon && (e.ManualKind is BuffKind.Mount or BuffKind.Placeable or BuffKind.Sentry)))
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
        // Stable slot ordering (including first-wins duplicate slots), with
        // no LINQ GroupBy objects or per-group delegate/iterator allocations.
        var valid = new List<BuffEntry>();
        var seen = new HashSet<int>();
        // The input may be arbitrary or lazy; OrderBy preserves equal-slot order.
        foreach (var entry in source.OrderBy(e => e.Slot))
            if (entry.Slot >= 0 && entry.Type > 0 && seen.Add(entry.Slot))
                valid.Add(entry);
        return BuildUniqueOrdered(valid, options);
    }

    // Snapshot already visits valid native slots in ascending order.
    // Validate the fast-path contract and use the stable general path on
    // any unexpected input, rather than relaxing deduplication.
    internal static BuffGroup[] BuildOrdered(IReadOnlyList<BuffEntry> source, GroupOptions options)
    {
        int previous = -1;
        for (int i = 0; i < source.Count; i++)
        {
            var entry = source[i];
            if (entry.Slot <= previous || entry.Type <= 0) return Build(source, options);
            previous = entry.Slot;
        }
        return BuildUniqueOrdered(source, options);
    }

    private static BuffGroup[] BuildUniqueOrdered(IReadOnlyList<BuffEntry> valid, GroupOptions options)
    {
        if (valid.Count == 0) return Array.Empty<BuffGroup>();
        var identities = new HashSet<(string, int)>(valid.Count);
        HashSet<(string, int)> duplicateTypes = null;
        for (int i = 0; i < valid.Count; i++)
        {
            var entry = valid[i];
            if (!identities.Add((entry.Owner, entry.Type)))
                (duplicateTypes ??= new HashSet<(string, int)>()).Add((entry.Owner, entry.Type));
        }

        // Count by group first so the published snapshot owns exactly one
        // array per group. Bound stack use even with large modded buff limits.
        int n = valid.Count;
        Span<int> indices = n <= 256 ? stackalloc int[n] : new int[n];
        Span<int> counts = n <= 256 ? stackalloc int[n] : new int[n];
        var groups = new Dictionary<GroupKey, int>();
        for (int i = 0; i < n; i++)
        {
            var entry = valid[i];
            GroupKey key = Key(entry, options, duplicateTypes?.Contains((entry.Owner, entry.Type)) == true);
            if (!groups.TryGetValue(key, out int index))
            {
                index = groups.Count;
                groups.Add(key, index);
                counts[index] = 0;
            }
            indices[i] = index;
            counts[index]++;
        }
        var members = new BuffEntry[groups.Count][];
        for (int i = 0; i < members.Length; i++)
        {
            members[i] = new BuffEntry[counts[i]];
            counts[i] = 0;
        }
        for (int i = 0; i < n; i++)
        {
            int index = indices[i];
            var entry = valid[i];
            members[index][counts[index]++] = RulePresentation.ResolveEntry(entry, options);
        }
        var result = new BuffGroup[groups.Count];
        foreach (var pair in groups)
        {
            bool debuff = false;
            RuleMark mark = RuleMark.None;
            var children = members[pair.Value];
            foreach (var entry in children)
            {
                debuff |= entry.Kind == BuffKind.Debuff;
                mark = mark | entry.Mark;
            }
            result[pair.Value] = new BuffGroup(pair.Key, children, children[0].Slot, debuff, mark);
        }
        Array.Sort(result, (a, b) => Compare(a, b, options));
        return options.Enabled ? ApplyStatusPlacement(result) : result;
    }

    private static GroupKey Key(BuffEntry entry, GroupOptions o, bool duplicate)
    {
        var individual = new GroupKey(GroupKind.Individual, entry.Owner, entry.Type, duplicate ? entry.Slot : -1);
        if (!o.Enabled)
            return individual;
        if (entry.StatusBuff)
            return new GroupKey(GroupKind.Status, entry.Owner, entry.Type, duplicate ? entry.Slot : -1);
        int custom = CustomGroupPolicy.Selected(entry.CustomMask, o);
        if (custom != 0)
            return new GroupKey(GroupKind.Custom, "", custom, -1);
        if (entry.Excluded)
            return individual;
        if (entry.Kind == BuffKind.Unknown)
            return individual;

        GroupKey Group(GroupKind kind, string owner = "") => new(kind, owner, 0, -1);
        GroupKey Owner() => string.IsNullOrEmpty(entry.Owner) ? individual :
            entry.Owner == "Terraria" ? (o.Terraria ? Group(GroupKind.Terraria) : individual) :
            (o.Mods ? Group(GroupKind.Mod, entry.Owner) : individual);

        // The three effective companion modes never create singleton pet groups.
        GroupKey Companion(BuffKind kind)
        {
            if (!o.Companions) return individual;
            if (!o.SplitCompanions) return Group(GroupKind.Companions);
            return kind == BuffKind.Mount ? individual : Group(GroupKind.Pets);
        }

        return entry.Kind switch
        {
            BuffKind.Debuff => o.Debuff ? Group(GroupKind.Debuff) : individual,
            BuffKind.Sentry => o.Summon ? Group(o.SplitSummons ? GroupKind.Sentries : GroupKind.Summon) : individual,
            BuffKind.Summon => o.Summon ? Group(o.SplitSummons ? GroupKind.Minions : GroupKind.Summon) : individual,
            BuffKind.Equipment => individual, // Legacy sentinel is never a display category.
            BuffKind.Armor => o.Equipment ? Group(o.SplitEquipment ? GroupKind.Armor : GroupKind.Equipment) : individual,
            BuffKind.Accessory => o.Equipment ? Group(o.SplitEquipment ? GroupKind.Accessory : GroupKind.Equipment) : individual,
            BuffKind.Placeable => o.Placeables ? Group(GroupKind.Placeable) : individual,
            BuffKind.Pet => Companion(entry.Kind),
            BuffKind.LightPet => Companion(entry.Kind),
            BuffKind.Mount => Companion(entry.Kind),
            BuffKind.Banner => individual,
            BuffKind.Ordinary => o.OrdinaryAcrossMods && !string.IsNullOrEmpty(entry.Owner) ? Group(GroupKind.Ordinary) : Owner(),
            _ => individual
        };
    }

    // Fixed presentation bands. Membership/ownership cannot move a functional
    // group ahead of ordinary or equipment, nor between native/Mod bands.
    // All standalone entries follow all groups; positive then warning entries.
    private static int FunctionalRank(GroupKind kind) => kind switch
    {
        GroupKind.Equipment => 1, GroupKind.Armor => 2, GroupKind.Accessory => 3,
        GroupKind.Summon or GroupKind.Minions => 4, GroupKind.Sentries => 5,
        GroupKind.Placeable => 6, GroupKind.Companions => 7, GroupKind.Pets => 8, _ => -1
    };

    private static int Rank(BuffGroup group)
    {
        if (group.Key.Kind == GroupKind.Individual) return group.IsDebuff ? 103 : 102;
        if (group.Key.Kind == GroupKind.Custom) return 60;
        if (group.IsDebuff) return group.Key.Kind == GroupKind.Debuff ? 101 : 100;
        if (group.Key.Kind is GroupKind.Terraria or GroupKind.Ordinary) return 0;
        int functional = FunctionalRank(group.Key.Kind);
        if (functional >= 0) return functional;
        return group.Key.Kind == GroupKind.Mod ? 20 : 70;
    }

    // Body-only sentries have no native Buff slot. Insert the collection
    // after checking native visibility, preserving other groups and pins.
    internal static BuffGroup[] AddSentryCollection(BuffGroup[] groups, BuffGroup added, GroupOptions options)
    {
        int index = Array.FindIndex(groups, g => g.Key.Kind == GroupKind.Minions);
        if (index >= 0) index++;
        else
        {
            index = Array.FindIndex(groups, g => g.Key.Kind != GroupKind.Status && Compare(added, g, options) < 0);
            if (index < 0) index = groups.Length;
        }
        var result = new BuffGroup[groups.Length + 1];
        Array.Copy(groups, result, index);
        result[index] = added;
        Array.Copy(groups, index, result, index + 1, groups.Length - index);
        return ApplyStatusPlacement(result);
    }

    // Sort the original presentation first, then insert only the status bands.
    // NativeOrder retains every non-status relative position.
    private static BuffGroup[] ApplyStatusPlacement(BuffGroup[] ordered)
    {
        int count = 0;
        foreach (var group in ordered)
            if (group.Key.Kind == GroupKind.Status) count++;
        if (count == 0) return ordered;
        var pinned = new List<BuffGroup>(count);
        var trailing = new List<BuffGroup>(count);
        var normal = new List<BuffGroup>(ordered.Length - count);
        int afterCollections = 0;
        foreach (var group in ordered)
        {
            if (group.Key.Kind == GroupKind.Status)
            {
                (group.Children[0].Placement.PinToTop ? pinned : trailing).Add(group);
                continue;
            }
            normal.Add(group);
            if (group.Key.Kind != GroupKind.Individual) afterCollections = normal.Count;
        }
        pinned.Sort(CompareStatus);
        trailing.Sort(CompareStatus);
        int cursor = 0;
        foreach (var group in pinned) ordered[cursor++] = group;
        for (int i = 0; i < afterCollections; i++) ordered[cursor++] = normal[i];
        foreach (var group in trailing) ordered[cursor++] = group;
        for (int i = afterCollections; i < normal.Count; i++) ordered[cursor++] = normal[i];
        return ordered;
    }

    private static int CompareStatus(BuffGroup a, BuffGroup b)
    {
        var left = a.Children[0];
        var right = b.Children[0];
        int preference = right.Placement.PreferredIndex.HasValue.CompareTo(left.Placement.PreferredIndex.HasValue);
        if (preference != 0) return preference;
        int index = Nullable.Compare(left.Placement.PreferredIndex, right.Placement.PreferredIndex);
        if (index != 0) return index;
        int owner = StringComparer.Ordinal.Compare(left.Owner, right.Owner);
        if (owner != 0) return owner;
        int name = StringComparer.Ordinal.Compare(left.StatusName, right.StatusName);
        return name != 0 ? name : a.Anchor.CompareTo(b.Anchor);
    }

    private static int Compare(BuffGroup a, BuffGroup b, GroupOptions o)
    {
        if (o.Enabled && !o.NativeOrder)
        {
            int rank = Rank(a).CompareTo(Rank(b));
            if (rank != 0)
                return rank;
            if (a.Key.Kind == GroupKind.Custom && b.Key.Kind == GroupKind.Custom)
                return a.Key.Type.CompareTo(b.Key.Type);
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
