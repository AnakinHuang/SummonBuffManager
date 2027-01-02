"""Static repository checks only. Never equate these with Build + Reload."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
from normalize_text import localization_issues
from publication_contract import audit_release_version

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser()
parser.add_argument("--final", action="store_true")
parser.add_argument("--source-only", action="store_true", help="Authoring-only check; skips unavailable shared blob, never final")
args = parser.parse_args()
errors = []


def require(condition, message):
    if not condition:
        errors.append(message)


def read(name):
    return (root / name).read_text(encoding="utf-8")


build = dict(line.split(" = ", 1) for line in read("build.txt").splitlines() if " = " in line)
expected_title = "[c/F0A66E:Summon & Buff] [c/E3C989:Manager] [c/F0A66E:召唤与Buff][c/E3C989:管理器]"
require(build.get("displayName") == expected_title, "Native bilingual title")
clean = re.sub(r"\[c/[0-9A-Fa-f]{6}:([^\]]+)\]", r"\1", expected_title)
require(clean == "Summon & Buff Manager 召唤与Buff管理器" and len(clean.encode()) < 128, "Clean title length")
require(build.get("side") == "Both", "Both-side capacity")
require("docs/*" in build.get("buildIgnore", ""), "Exclude docs")
require(".gitattributes" in build.get("buildIgnore", "").split(", "), "Exclude Git attributes")
require((root / ".gitattributes").is_file() and "* text=auto eol=lf" in read(".gitattributes"), "LF checkout policy")
require(audit_release_version(build, "SummonBuffManager", args.final), "Tracked build version / final release target")
config = read("Common/BuffCapacityConfig.cs")
require("ConfigScope.ServerSide" in config and config.count("[ReloadRequired]") == 2, "Server-side reload settings")
require("[Range(44, 200)]" in config and "TotalBuffSlots = CapacityPolicy.Default" in config and "[DefaultValue(CapacityPolicy.Default)]" in config and "internal const int Default = 99;" in read("Common/CapacityPolicy.cs"), "Total capacity and default 99")
require("[DefaultValue(true)]" in config and "public bool ExactCapacity = true;" in config, "Our Team-requested exact default on; reload only")
require("[BackgroundColor(73, 53, 42, 216)]" in config and "[BackgroundColor(101, 70, 50, 224)]" in config and "[SliderColor(240, 166, 110)]" in config, "Series theme")
require("[BackgroundColor(116, 46, 53)]" in config, "Risk red")
mod = read("SummonBuffManager.cs")
require("override uint ExtraPlayerBuffSlots" in mod and "Player.MaxBuffs" in mod and "owned?.Dispose()" in mod, "Native capacity and lifecycle")
require("exact && (exactHook == null || !exactHook.Applied || actual != requested)" in mod, "Strict mode checks")
hook = read("Common/ExactCapacityHook.cs")
require('GetMethod("ResizeArrays"' in hook and 'GetField("extraPlayerBuffCount"' in hook and "orig();\n        if (disposed) return;\n        extraCount.SetValue" in hook and "owned?.Dispose()" in hook, "Narrow load hook")
planner = read("Common/Minions/MinionPlanner.cs")
system = read("Common/Minions/MinionPrioritySystem.cs")
tracker = read("Common/Minions/MinionSpawnTracker.cs")
authority = read("Common/Minions/MinionAuthorityConfig.cs")
priority = read("Common/Minions/MinionPriorityConfig.cs")
sentries = read("Common/Minions/SentryPrioritySystem.cs")
require(all(key in priority for key in ("SentryApplicationScope", "SentryRemovalMode", "SentryDropFirst", "SentryDropLast", "SentryNativeOnly"))
        and "AllowSentryPriority" in authority, "Independent sentry priority and authority")
require(all(key in sentries for key in ("p.WipableTurret", "ProjectileID.Sets.SentryShot", "spawn.Order > settled",
        "On_Player.UpdateMaxTurrets", "MinionPlanner.Select", "plan.Select", "MinionPrioritySystem.Owns(player)")),
        "Sentry preview, owner and placement safeguards")
require("ConfigScope.ServerSide" in authority and "countsAsHostForGameplay" in authority and "public bool AllowPriority = true" in authority, "Server policy authority")
require('[Header("ServerSettings")]' in authority and '[Header("Policy")]' in authority and '[Header("General")]' not in authority, "Server Settings is the first authority section")
require("ConfigScope.ClientSide" in priority and "public MinionPriorityScope ApplicationScope = MinionPriorityScope.Both;" in priority and "[DefaultValue(MinionPriorityScope.Both)]" in priority and "MinionPriorityScopePolicy.Resolve(ApplicationScope" in priority and "DefaultValueHandling.Include" in priority and all(f'JsonProperty("{name}",' in priority for name in ("Enabled", "HandleNewSummons", "HandleCapacityDrop")) and all(f"Settings.{name}" in system for name in ("PriorityEnabled", "AppliesToNewSummons", "AppliesToCapacityDrop")), "Local application scope defaults and legacy migration")
require(all(f"List<ProjectileDefinition> {name}" in priority for name in ("DropFirst", "DropLast", "NativeOnly")), "Stable native priority definitions")
require("On_Player.FreeUpPetsAndMinions += BeforeStaffSummon" in system and "On_Player.FreeUpPetsAndMinions -= BeforeStaffSummon" in system and system.count("orig(player, item);") == 1, "Balanced staff hook")
require("PreUpdateProjectiles()" in system and "CapacityCheckPolicy.ShouldCheck" in system and "capacityCheckedRevision" in system and "limit < previousLimit" in read("Common/Minions/MinionPlanner.cs") and "Main.myPlayer" in system, "Owner-scoped capacity transition")
require("OnSpawn(" in tracker and "OnKill(" in tracker and "record.Sequence == candidate.Sequence" in system, "Spawn identity and lifecycle")
require("MinionCannotBeFreed" in system and "NativeSpecial" in system and "nativeOnly.Contains" in system and "p.Kill();" in system and 'ModLoader.HasMod("FIFO_Minions")' in system, "Native compatibility and kill path")
require("MinionPlanner.Select" in system and "if (count == 0)" in system and "StillMatches" in system and "collect: false" in system, "Preflight and revalidation")
require("Epsilon" in planner and "a.Sequence.CompareTo(b.Sequence)" in planner and "b.Sequence.CompareTo(a.Sequence)" in planner and "ranks.TryAdd" in planner, "Deterministic strict FIFO/FILO planner")
require("MinionRemovalMode RemovalMode = MinionRemovalMode.FILO;" in priority and "MinionPlanner.Select(candidates, deficit, mode)" in system and "SmartStateLimit = 4096, SmartWorkLimit = 131072" in planner and "OptimizeRank" in planner and "Earlier" in planner and "available + Epsilon < deficit" in planner and "CoupledModType" in system and "!item.sentry" in system and "roster changed during smart plan; native fallback" in system, "Rank-preserving bounded smart removal and native safety")
require("passed != 43" in read("docs/minion_policy_tests.cs.txt"), "Explicit minion planner test count")
require("MinionRemovalMode.FILO)]" in priority and "JsonConverter(typeof(MinionRemovalModeJsonConverter))" in priority and "FILO = 0,\n    SmartFILO = 1,\n    FIFO = 2,\n    SmartFIFO = 3" in planner and "MinionRemovalModeEncoding.FromWire" in read("Common/Minions/MinionRemovalModeJsonConverter.cs") and "MinionRemovalModeEncoding.ToWire" in read("Common/Minions/MinionRemovalModeJsonConverter.cs"), "Strict FILO default, native/LMC order, independent stable wire encoding")
require((root / "docs/test_minion_policy.py").is_file() and (root / "docs/minion_policy_tests.cs.txt").is_file(), "Independent C# planner tests")
# Lexical regression guard, not a substitute for semantic C# review.
# Python raw regex strings use a single backslash for regex escapes.
member = r"\.(?:maxMinions|slotsMinions|numMinions|active|owner|identity|type|ai|localAI)\b\s*(?:\[[^\]\r\n]*\])?"
mutation = r"\s*(?:=(?!=|>)|(?:\+|-|\*|/|%|&|\||\^|<<|>>|>>>|\?\?)=|\+\+|--)"
state_write = re.compile(member + mutation + r"|(?:\+\+|--)\s*[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*" + member)
write_fixtures = (
    "p.active = false;", "p.ai[0] = 1;", "p.localAI[1] += 2;",
    "player.maxMinions -= 1;", "p.numMinions++;", "--player.maxMinions;",
    "++Main.LocalPlayer.maxMinions;", "p.ai [ 0 ] ??= x;", "p.type >>= 1;",
)
read_fixtures = (
    "p.owner == 2", "p.active != false", "p.type >= 0",
    "p.ai[0] <= 3", "p.Kill();", "var x = p.maxMinions;",
    "p.activeCount = 0;", "p.type => 1", "p.owner is 2",
    "this.buffId = buffId;",
)
for sample in write_fixtures:
    require(state_write.search(sample) is not None, f"State guard missed write fixture: {sample}")
for sample in read_fixtures:
    require(state_write.search(sample) is None, f"State guard rejected read fixture: {sample}")
ignored_source_dirs = {".git", ".vs", ".idea", ".vscode", "bin", "obj"}
for path in root.rglob("*.cs"):
    if any(part.lower() in ignored_source_dirs for part in path.relative_to(root).parts[:-1]):
        continue
    s = path.read_text(encoding="utf-8")
    require("Array.Resize" not in s and not re.search(r"\.buff(?:Type|Time)\s*(?:\[.*?\])?\s*=(?!=)", s), f"No live array writes: {path.name}")
    require(state_write.search(s) is None, f"No direct minion/projectile state writes: {path.name}")
    # Only the reviewed local lifecycle of SBM's own informational Buff may
    # use native AddBuff/DelBuff. Pin the entire reviewed source (including
    # ownership, slot selection and capacity guards), then check all remaining
    # text normally. Any future source change requires a fresh review.
    mutation_source = s
    if path.relative_to(root).as_posix() == "Common/Status/SummonManagerStatusSystem.cs":
        raw = path.read_bytes()
        require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest()
                == "312e02c5329f76a51e8ff4c630be3fe49cfe3439", "Reviewed own status Buff lifecycle source")
        for statement, count in (("p.DelBuff(own);", 1),
                                 ("p.AddBuff(buffType, OwnStatusPolicy.Duration, quiet: true);", 2)):
            require(s.count(statement) == count, "Exact own status Buff operation: " + statement)
            mutation_source = mutation_source.replace(statement, "", count)
    require(".DelBuff(" not in mutation_source and ".ClearBuff(" not in mutation_source
            and ".AddBuff(" not in mutation_source, f"No state mutation: {path.name}")


def keys(data):
    paths = []
    dotted_headers = []
    empty_enum_tooltips = set()
    groups = []
    multiline = False
    for line in data.splitlines():
        if line.strip() == "'''":
            multiline = not multiline
        if multiline or not line.strip() or line.strip() == "'''":
            continue
        if line.strip() == "}":
            groups.pop()
            continue
        match = re.match(r"\s*([A-Za-z][A-Za-z0-9_.]*):\s*(.*)$", line)
        if match:
            key, value = match.groups()
            path = ".".join(groups + [key])
            paths.append(path)
            # tML emits an empty enum-type tooltip in its default language
            # and a commented placeholder in a translated language.
            # Never exempt an enum member tooltip or nonempty translation.
            if path in {f"Configs.{mode}.Tooltip" for mode in ("HudCompatibilityMode", "MinionPriorityScope", "MinionRemovalMode", "OrdinaryGroupingMode", "SummonGroupingMode", "EquipmentGroupingMode", "CompanionGroupingMode", "RuleBadgeMode", "RemovalBadgeMode")} and value.strip() == '""':
                empty_enum_tooltips.add(path)
            if key.startswith("Headers."):
                dotted_headers.append(path)
            if value == "{":
                groups.append(key)
    return paths, dotted_headers, empty_enum_tooltips


require(root.name == "SummonBuffManager", "Source folder must be SummonBuffManager")
require((root / "SummonBuffManager.csproj").is_file() and "class SummonBuffManager : Mod" in mod, "Canonical internal identity")
require(not (root / "BuffSummonManager.csproj").exists() and not (root / "BuffSummonManager.cs").exists(), "No obsolete internal identity")
require({p.relative_to(root).as_posix() for p in (root / "Localization").rglob("*.hjson")} == {"Localization/Config/en-US_Mods.SummonBuffManager.hjson", "Localization/Config/zh-Hans_Mods.SummonBuffManager.hjson"}, "Exact native localization paths; review and back up obsolete duplicates")
localized = []
localized_empty = []
for lang, warning in (("en-US", "Use at your own risk"), ("zh-Hans", "后果自负")):
    p = root / "Localization/Config" / f"{lang}_Mods.SummonBuffManager.hjson"
    raw = p.read_bytes()
    data = raw.decode("utf-8-sig")
    require(b"\r" not in raw, f"{lang}: LF required (run python docs/normalize_text.py)")
    require(raw.endswith(b"\n"), f"{lang}: final newline required (run python docs/normalize_text.py)")
    require(not raw.startswith(b"\xef\xbb\xbf"), f"{lang}: UTF-8 BOM not allowed (run python docs/normalize_text.py)")
    require(data.splitlines()[0] == f'DisplayName: "{expected_title}"', f"{lang}: bilingual title")
    require('[i:289]' in data and f'[c/FF6E6E:［{warning}］]' in data, f"{lang}: native section/risk tooltip")
    require("[c/FF9696:" in data, f"{lang}: risk label")
    paths, dotted_headers, empty_enum_tooltips = keys(data)
    require(len(paths) == len(set(paths)), f"{lang}: unique localization paths")
    # The native serializer preserves dotted single-child sections.
    single_headers = {"Configs.BuffCapacityConfig.Headers.Capacity"}
    require(all("Configs.MinionAuthorityConfig.Headers." + section in paths for section in ("ServerSettings", "Policy")),
            f"{lang}: nested server policy headers")
    # Check the actual authority config/field and localized rejection key, not
    # English text anywhere in either language file. Keep the approved V.4 body.
    header, label, tooltip, rejection = (
        ("[i:327] Server settings", "Prevent clients from modifying server-side settings",
         "Default on. Prevents clients from modifying server-side settings; only the host can change them. "
         "When off, connected clients may request ordinary server-side changes through native server validation. "
         "Only the host or offline server operator can change this protection.",
         "Only the host can modify server-side settings.")
        if lang == "en-US" else
        ("[i:327] 服务端设置", "禁止客户端修改服务端设置",
         "默认开启。禁止客户端修改服务端设置，仅房主可以修改。关闭后，已连接的客户端可以通过服务器原生验证，"
         "申请修改普通服务端设置。仅房主或离线服务器管理员可以修改此保护选项。",
         "仅房主可以修改服务端设置。"))
    authority = re.search(r"(?ms)^\tMinionAuthorityConfig: \{\n(.*?)^\t\}", data)
    authority_body = authority.group(1) if authority else ""
    restriction = re.search(r"(?ms)^\t\tRestrictServerConfigChanges: \{\n(.*?)^\t\t\}", authority_body)
    restriction_body = restriction.group(1) if restriction else ""
    tooltip_match = re.search(r"(?ms)^\t\t\tTooltip:\s*\n\s*'''\n(.*?)^\s*'''", restriction_body)
    joiner = " " if lang == "en-US" else ""
    actual_tooltip = joiner.join(line.strip() for line in tooltip_match.group(1).splitlines() if line.strip()) if tooltip_match else ""
    rejection_match = re.search(r"(?m)^Authority\.HostOnly:\s*(.+)$", data)
    if not rejection_match:
        authority_root = re.search(r"(?ms)^Authority: \{\n(.*?)^\}", data)
        rejection_match = re.search(r"(?m)^\s+HostOnly:[ \t]*(.+)$", authority_root.group(1)) if authority_root else None
    require(f'ServerSettings: "{header}"' in authority_body and
            f"Label: {label}" in restriction_body and actual_tooltip == tooltip and
            rejection_match is not None and rejection_match.group(1).strip().strip('"') == rejection,
            f"{lang}: shared Server Settings protection wording")
    priority_header = "Configs.MinionPriorityConfig.Headers"
    priority_paths = {priority_header + "." + name for name in ("Policy", "Priority", "Compatibility", "Sentries", "Diagnostics")}
    require(set(dotted_headers) == single_headers and len(dotted_headers) == len(single_headers),
            f"{lang}: native single-child dotted Headers")
    require("Configs.BuffHudConfig.Headers" in paths and all("Configs.BuffHudConfig.Headers." + name in paths for name in ("General", "Grouping", "Appearance", "Rules", "Custom", "StatusDisplay", "Diagnostics")), f"{lang}: HUD native sections")
    require(priority_header in paths and priority_paths.issubset(paths),
            f"{lang}: native nested summon priority Headers")
    localized.append(paths)
    localized_empty.append(empty_enum_tooltips)
# Ignore only a genuinely empty optional enum-type tooltip when absent
# in the other language. Keep duplicate, member, nonempty, and order checks.
parity_paths = [[path for path in paths if not (
    path in localized_empty[i] and path not in localized[1 - i])]
    for i, paths in enumerate(localized)]
require(parity_paths[0] == parity_paths[1], "HJSON key order parity (actual serializer still required)")
hud_config = read("Common/Hud/BuffHudConfig.cs")
hud_preview = read("Common/Hud/BuffHudPreviewSystem.cs")
require("ConfigScope.ClientSide" in hud_config and "public bool Enabled = true" in hud_config and "public OrdinaryGroupingMode OrdinaryGrouping = OrdinaryGroupingMode.BySource;" in hud_config and "public EquipmentGroupingMode EquipmentGrouping = EquipmentGroupingMode.Off;" in hud_config and "public CompanionGroupingMode CompanionGrouping = CompanionGroupingMode.Combined;" in hud_config, "Client HUD grouping defaults")
require(all(f"List<BuffDefinition> {name}" in hud_config for name in ("ExcludedBuffs", "SummonBuffs", "EquipmentBuffs", "ArmorBuffs", "AccessoryBuffs", "PlaceableBuffs", "MountBuffs", "PositiveBuffs")), "Stable Buff definitions")
require("public bool DebugMode { get; set; }" in hud_config and "IncludeBanners" not in hud_config and "BannerBuffs" not in hud_config, "HUD debug and native banner policy")
snapshot = read("Common/Hud/BuffSnapshot.cs")
require(all(token in snapshot for token in ("Mount.mounts", "data.extraBuff", "CalamityMod.Buffs.Summon.BaseSummonBuff", "ContentSamples.ItemsByType", "player.ownedProjectileCounts", "BuffClassification.Decide")), "Source-backed classification evidence")
require("[SBM][HUD][BEGIN]" in hud_preview and "[SBM][HUD][CLASSIFY]" in hud_preview and "[SBM][HUD][END]" in hud_preview, "Bounded structured diagnostics")
require('Main.debuff[id] ? "Debuff" : "Buff"' in snapshot and "ModContent.GetModBuff(id)" in snapshot and "nativeClass={NativeClass(id)}" in snapshot, "Independent native classification baseline")
require("const int PageSize = 100" in snapshot and "Take(PageSize)" in snapshot and "[SBM][HUD][CATALOG]" in hud_preview, "Explicit bounded native registry catalog")
require("ordinaryItems" not in snapshot and "native-positive-owner" in read("Common/Hud/BuffGrouping.cs"), "Native positive fallback independent of timers")
require(all(token in hud_config for token in ("[DefaultValue(EquipmentGroupingMode.Off)]", "public EquipmentGroupingMode EquipmentGrouping = EquipmentGroupingMode.Off;", 'JsonProperty("SplitEquipment",', "HudGroupingPolicy.ResolveEquipment(EquipmentGrouping, legacyEquipment, legacySplitEquipment)", "SplitEquipment: EquipmentGrouping == EquipmentGroupingMode.Separate", "public bool GroupPlaceables;")), "Optional equipment grouping and stations")
grouping = read("Common/Hud/BuffGrouping.cs")
require("BuffKind.Equipment => individual" in grouping and "manual-equipment-resolved" in grouping and "equipment-rule-needs-subtype" in grouping, "Equipment merge is presentation only; no generic third category")
require("ManualRuleIssues(config)" in hud_preview and "RuleReviewPending" in hud_config and "ShowMarked" in read("Common/Hud/BuffHudPreviewState.cs"), "Invalid equipment rule feedback")
require("BannerNativeTooltip" in read("Common/Hud/BuffHudPreviewState.cs"), "Native banner detail fallback")
require(re.search(r'\[DefaultValue\(false\)\]\s*\[BackgroundColor\([^\n]+\)\]\s*public bool CustomEnabled \{ get; set; \}', hud_config) is not None and hud_config.count('new("Terraria", "None")') == 3 and "if (!Valid(icon)) icon = 0;" in snapshot, "Opt-in custom defaults and fallback")
require("customDefinition=" in snapshot and "nativeSlotActive=" in snapshot and "mark={group.Mark}" in snapshot, "Explicit diagnostic evidence of custom membership")
require("Classify(e with { ManualCount = 0 })" in grouping and "RuleMark.Rejected" in grouping and "RuleMark.Corrected" in grouping, "Rejected rule automatic fallback and correction state")
require("List<BuffDefinition> CustomBuffs" in hud_config and "BuffDefinition CustomGroupIcon" in hud_config and "GroupKind.Custom" in grouping and "public bool CustomEnabled { get; set; }" in hud_config, "Explicit opt-in custom presentation group")
require("CustomGroupPolicy.Selected(entry.CustomMask, o)" in grouping and "mark | entry.Mark" in grouping and "manual-source-mismatch" in grouping, "Custom precedence and independent rule marks")
require("RowColor" in read("Common/Hud/BuffHudPreviewState.cs") and "AddBadge(RuleMark.Rejected" in read("Common/Hud/BuffHudPreviewState.cs") and "AddBadge(RuleMark.Corrected" in read("Common/Hud/BuffHudPreviewState.cs") and "ShowWithHeadings" in read("Common/Hud/HudTooltipText.cs"), "Rule label colors and complete headings")
require("new Color(185, 72, 72)" in read("Common/Hud/RuleBadge.cs") and "SummonBuffManager.Accent" in read("Common/Hud/RuleBadge.cs"), "Collection rule badge palette")
require(re.search(r"\[DefaultValue\(false\)\]\s*\[BackgroundColor\([^\n]+\)\]\s*public bool GroupPlaceables;", hud_config) is not None, "Station grouping defaults off")
require(re.search(r"reviewed\s*\[[^\n]+\]\s*=\s*BuffKind\.Unknown\b", snapshot) is None, "No artificial unknown reviewed identity")
require("Main.GetBuffTooltip(player, id)" in read("Common/Hud/BuffHudPreviewState.cs") and "HudTooltipText.Show" in read("Common/Hud/BuffHudPreviewState.cs"), "Native tooltip and owner presentation")
hud_state = read("Common/Hud/BuffHudPreviewState.cs")
require("internal static string OwnerTitle(string owner)" in hud_state and "string title = OwnerTitle(owner);" in hud_state and "NativeGroupRenderState.ShowGroupTooltip(spriteBatch, group" in hud_state and "textOnly: true" in hud_state and "source.DisplayName" in hud_state and "rgb[^6..]" in hud_state, "Shared native rich mod title in group tooltip and ownership footer")
require("LegacyGameInterfaceLayer" in hud_preview and "layers.Insert" in hud_preview and "layer.Active =" not in hud_preview and "layers.Remove" not in hud_preview, "Additive preview only")
require((root / "docs/test_buff_grouping.py").is_file() and (root / "docs/buff_grouping_tests.cs.txt").is_file(), "Independent grouping fixtures")
native_probe = read("Common/Hud/NativeBuffProbe.cs")
require(native_probe.count("orig(drawBuffText, slot, x, y)") == 1 and "return result;" in native_probe and "owned?.Dispose();" in native_probe, "Native probe forwards exactly once and disposes")
require("timer.Elapsed.TotalSeconds >= 45" in native_probe and "probe.Finished" in hud_preview and "StopProbe();" in hud_preview, "Bounded diagnostic lifetime")

shadow = read("Common/Hud/NativeHudLayoutPlanner.cs")
require("ambiguous-native-coordinate" in shadow and "membership-mismatch" in shadow and "NativeHudLayoutPlanner.TryPlan" in native_probe and "ReportShadow" in native_probe, "Fail-closed native HUD shadow planning")
require((root / "docs/test_native_hud_layout.py").is_file() and (root / "docs/native_hud_layout_tests.cs.txt").is_file(), "Independent native HUD layout fixtures")
require(all(name in hud_preview for name in ("DrawInterface_Resources_Buffs", "DrawInventory", "MouseText_DrawBuffTooltip", "TryRemovingBuff", "ModuleVersionId")), "Native HUD entry-point fingerprints")

compat = read("Common/LiveConfigCompatibility.cs")
stats = read("Common/Hud/BuffStatistics.cs")
require("GetReadOnlyPanelApiVersion" in compat and "RegisterReadOnlyPanel" in compat and "Main.dedServ" in compat and "GetBuffStatisticsRowsV1" in compat and "GetBuffStatisticsApiVersion" in mod and "GetBuffStatisticsRowsV1" in mod, "Optional versioned LMC statistics panel")
require(all(token in stats for token in ("player.slotsMinions", "player.maxMinions", "player.numMinions", "Player.MaxBuffs", "Array.Empty<string[]>()")), "Native read-only statistics counters")

require(all(token in stats for token in ("Buffs.Requested", "Buffs.Actual", "Buffs.Mode", "RequestedCapacity", "ExactCapacity")), "Requested and actual capacity kept distinct in read-only stats")
require(hud_preview.count("!ModContent.GetInstance<BuffHudConfig>().Enabled") >= 4 and "PreviewDisabled" in read("Common/Hud/BuffHudPreviewCommand.cs"), "Master switch gates preview open, update, layer and draw")
require("schema=III-B.1-r2" in hud_preview, "Explicit runtime diagnostic schema")

renderer = read("Common/Hud/NativeGroupRenderer.cs")
render_state = read("Common/Hud/NativeGroupRenderState.cs")
require("public int GroupOpacity = 75;" in hud_config and "public bool ShowUsageHints = true;" in hud_config, "Native render appearance defaults")
require(all(token in renderer for token in ("IconSize = 32", "StepX = 38", "StepY = 50", "RuleBadge.DrawAt", "TextureAssets.Buff", "GroupKind.Individual")), "Native pixel renderer and shared badges")
require("ToggleRender()" in hud_preview and "new NativeGroupRenderState" in hud_preview and '"render"' in read("Common/Hud/BuffHudPreviewCommand.cs"), "Explicit additive native renderer test")
require("HudTooltipText.ShowWithHeadings(nativeTitle" in render_state and "OwnerLine(owner)" in render_state and "SentryRoster.Footer(player" in render_state and "player.slotsMinions" in read("Common/Hud/SentryRoster.cs") and "config.ShowUsageHints" in render_state, "Render roster tooltip and native summon slots")
require(all(token not in renderer + render_state for token in ("TryRemovingBuff(", "DelBuff(", "new Hook(", "BuffLoader.RightClick(")), "Render preview cannot cancel or hook native buffs")

require(all(token in hud_config for token in ("HudGroupingPolicy.ResolveOrdinary", "HudGroupingPolicy.ResolveEquipment", "HudGroupingPolicy.ResolveCompanion", "HudGroupingPolicy.ResolveRules", "HudGroupingPolicy.ResolveRemoval", "ShowOuterRuleBadges", "ShowInnerRuleBadges")), "Grouping selectors and independent badge scopes")
require("closePending" in hud_preview and "CloseNow()" in hud_preview and "HasPlayer()" in hud_preview, "Deferred preview closure and player lifecycle guard")
require("opacity * 1.2f" in renderer and "summonSlots" in renderer, "Proportional badges and summon slot counter")

require("public CompanionGroupingMode CompanionGrouping = CompanionGroupingMode.Combined;" in hud_config and all(f"BuffKind.{name} => Companion(entry.Kind)" in grouping for name in ("Pet", "LightPet", "Mount")) and "if (!o.Companions) return individual;" in grouping and "if (!o.SplitCompanions) return Group(GroupKind.Companions);" in grouping and "kind == BuffKind.Mount ? individual : Group(GroupKind.Pets)" in grouping and "bool SplitPets" not in grouping and 'JsonProperty("SplitPets",' in hud_config, "Three companion modes and legacy full-split migration")
require("public bool ColorCountersByRule = true;" in hud_config and "config.ColorCountersByRule" in render_state and "!colorCounters ? Color.White" in renderer and "DrawCaption(batch, summonSlots, bounds, count" in renderer, "Shared optional counter colors")
require("SummonCountPolicy.SlotRatio(" in read("Common/Hud/SentryRoster.cs") and
        "NativeHudLayoutPlanner.CaptionScale(" in renderer and "glyph.Padding.Y" in renderer and
        "Unexpected HUD slot ratio cases: {passed}/12" in read("docs/native_hud_layout_tests.cs.txt"),
        "Single readable outer slot ratio, independent of the two tooltip lines")
sentry_update = sentries.partition("public override void PostUpdatePlayers()")[2]
sentry_early, _, sentry_late = sentry_update.partition("public override void PostUpdateEverything()")
require("player.UpdateMaxTurrets();" in sentry_early and "Refresh(player);" not in sentry_early and
        "Refresh(player);" in sentry_late and "player.UpdateMaxTurrets();" not in sentry_late and
        "system.PostUpdateEverything();" in read("docs/tests/SentryProbe.cs.txt"),
        "Sentry HUD refresh after the native tick increment, separate from capacity cleanup")
require("FunctionalRank" in grouping and "GroupKind.Terraria or GroupKind.Ordinary) return 0" in grouping and "GroupKind.Equipment => 1, GroupKind.Armor => 2, GroupKind.Accessory => 3" in grouping and "group.Children.All(e => e.Owner" not in grouping and "if (group.IsDebuff)" in grouping, "Fixed semantic bands and final debuffs")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require('RenderRosterLimited: "' not in loc, f"{lang}: canonical native roster string")

frame = read("Common/Hud/NativeFrameProbe.cs")
observer = read("Common/Hud/NativeFrameDrawObserver.cs")
require(all(token in frame for token in ("DrawInterface_Resources_Buffs", "DrawBuffIcon", "MouseRectangle", "replacement=false", "NativeHudLayoutPlanner.TryPlan", "oldOuter?.Dispose()", "oldIcon?.Dispose()", "timer.Elapsed.TotalSeconds >= 45")), "Scoped same-frame native observation")
require("override void PostDraw" in observer and "NativeFrameProbe.ObservePost" in observer
        and "internal bool StartFrameProbe(bool compactMode = false, bool equipmentMode = false)" in hud_preview
        and "new NativeFrameProbe(message => Mod.Logger.Info(message), compactMode, equipmentMode, automatic)" in hud_preview
        and "if (frameProbe != null && frameProbe.Finished)" in hud_preview
        and 'CleanupPolicy.Attempt(current.Dispose, CleanupWarning, "frame detach")' in hud_preview
        and re.search(r'public override void OnWorldUnload\(\)\s*\{\s*StopFrameProbe\("world-unload"\);', hud_preview) is not None
        and "system.StartFrameProbe()" in read("Common/Hud/BuffHudPreviewCommand.cs"),
        "Passive native post-draw and explicit session lifetime")
require(all(token in frame for token in ('equipmentMode ? "DrawInventory" : "DrawInterface_Resources_Buffs"', "Main.EquipPage != 2", "NeedsPreflight", "ContextBlock(equipmentMode)", "native-scope-incomplete", "visibleRepeated=", "scope=equipment"))
        and "StartFrameProbe(equipmentMode: true)" in read("Common/Hud/BuffHudPreviewCommand.cs")
        and "schema=III-B.2c-2a scope=" in hud_preview,
        "Read-only equipment frame observation with independent context and coordinate evidence")
for lang in ("en-US", "zh-Hans"):
    require(all(token in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson") for token in ("EquipmentFrameStarted:", "EquipmentCompactStarted:", "TooltipOpacity:", "IndividualOpacity:")), f"{lang}: equipment and appearance controls")
require(all(token not in frame + observer for token in ("DelBuff(", "TryRemovingBuff(", "BuffLoader.RightClick(", "SpriteBatch.Begin(", "SpriteBatch.End(")), "Native observation has no cancellation or batch manipulation")

visibility = read("Common/Hud/NativeVisibilityPlanner.cs")
require("bool result = orig(batch, type, slot, ref parameters);" in frame and "oldPre?.Dispose()" in frame and "NativeVisibilityPlanner.TryPlan" in frame, "Actual aggregate PreDraw veto observed without modification")
require(all(token in visibility for token in ("custom-draw-veto", "callback-mismatch", "all-hidden-candidate", "BuffGrouping.Build", "NativeHudLayoutPlanner.TryPlan")), "Visible membership planning and conservative rejection")

compact = read("Common/Hud/NativeCompactDrawBuffer.cs")
compact_policy = read("Common/Hud/NativeCompactPolicy.cs")
require(all(token in compact for token in ("new ILHook(draw, Edit, null, false)", "hook.Apply()", "CheckExistingHooks", "unreviewed-detour:", "unreviewed-il:", "overlapping-compact-cells", "sites.Length != 2", "hits.Length != 1", "Fingerprint(draw, IconHash)", "unreviewed-global:", "unreviewed-buff:", "NativeCompactPolicy.Reject", "command.Draw(Vector2.Zero)", "DrawCompact(config", "owned?.Dispose()")), "Bounded audited local draw transaction and fail-closed compatibility")
require(all(token in compact_policy for token in ("veto-with-draw", "native-hover", "unexpected-native-draw", "command-membership", "invalid-group-count")), "Complete command coverage before compact submission")
require(all(token in compact for token in ("cursor.Goto(hits[0], MoveType.After)", "EmitDelegate<Func<bool, bool>>(NativeHit)", "NativeCompactPolicy.AllowNativeHit(buffering && !PassthroughSlot, hit)", "cell.Contains(mouse)", "PresentHover(groups[hovered]", "Main.LocalPlayer.mouseInterface = true", "Main.mouseLeftRelease = false", "Main.mouseRightRelease = false", "ShowGroupTooltip", "hoverFrames=", "blockedNativeHits=")) and "nativeHover |= result >= 0;" in frame and "nativeHover |= result >= 0 ||" not in frame, "Scoped native hit suppression and same-frame compact target ownership")
require('"native-input"' not in compact and '"compact-hover"' not in compact and 'if (reason != "master-disabled") failed = true;' in compact and "AllowNativeHit(bool capturing, bool nativeHit) => !capturing && nativeHit" in compact_policy, "No pointer-triggered layout fallback; manual rejection ends trial")
require("internal static void ShowGroupTooltip" in render_state and "L(hintKey)" in render_state, "Reuse frozen roster with contextual usage hint")
require("oldCompact?.Dispose()" in frame and "compact.Finish" in frame and "StartFrameProbe(true)" in read("Common/Hud/BuffHudPreviewCommand.cs"), "Explicit compact mode shares diagnostic disposal")
require("(!IsCompact && timer.Elapsed.TotalSeconds >= 45)" in frame and "IsCompact || NativeCompactPolicy.AllowInteraction" in frame and "NativeCompactPolicy.AllowInteraction(Main.hasFocus, Main.drawingPlayerChat, TextEntryActive())" in frame and "if (allowInteraction && hovered >= 0 && !StatisticsWindowSystem.PointerOwned)" in compact and "frameProbe?.ReportContext();" in hud_preview and 'StopFrameProbe("probe-switch")' in hud_preview and "contextLog.ShouldReport(state, FrameContext, timer.ElapsedMilliseconds)" in frame and "reported >= 32" in compact_policy, "Persistent compact session, separate input eligibility and bounded context diagnostics")
require('"no-active-buffs"' in compact and 'if (failed || events++ < 32)' in compact and "groups > visible || (groups == 0 && visible > 0)" in compact_policy, "Empty and unreduced frames are not terminal; hard failure is reported")
require(all(token not in compact for token in ("DelBuff(", "TryRemovingBuff(", "BuffLoader.RightClick(", "new Hook(", "SpriteBatch.Begin(", "SpriteBatch.End(")), "No global batch or native cancellation hook")

tooltip_layout = read("Common/Hud/GroupTooltipLayout.cs")
require(all(token in render_state for token in ("GroupTooltipLayout.TryPlan", "HudTooltipText.Wrap", "DrawColorCodedStringWithShadow", "NativeGroupRenderer.DrawPanel", "foreach (string line in foot)", "RulePresentation.HeadingParts(group.Mark, problems, L)", "L(hintKey)")), "Unified measured group tooltip with bottom ownership")
require(all(token in read("Common/Hud/GroupIcons.cs") for token in ("source.SmallModIcon", "source.ModIcon", "Mod.PlaceholderModIcon")) and all(token in renderer for token in ("new Color(23, 34, 56) * opacity", "Gold * opacity")), "Loader-owned mod icons and linked panel opacity")
require("compact && id == Terraria.ID.BuffID.MonsterBanner" in hud_state and "Main.bannerMouseOver = true;" in hud_state and "Main.instance.MouseTextHackZoom(bannerName, rare, 0, bannerTip)" in hud_state and "BuffLoader.ModifyBuffText" in hud_state and "compact: true" in compact, "Native banner hover delegation only from committed compact target")
require(all(token in tooltip_layout for token in ("PreferredWidth = 480", "Space(", "textHeight", "anchorBottom + Gap", "Math.Clamp")), "Pure viewport-bounded tooltip placement")

require("RuleProblem Problems" in grouping and "RuleUnresolvedShort" in grouping and "RuleBothProblemsBody" in grouping and "RuleUnresolved" in grouping and "RulePresentation.Text(mark, problems, L)" in hud_state and "group.Problems" in render_state and "entry.Problems" in hud_state, "Independent problem status and combined heading")
require("group.Key.Kind == GroupKind.Individual) return group.IsDebuff ? 103 : 102" in grouping, "All groups before independent entries")
require("new UIPanel { IgnoresMouseInteraction = true }" in renderer and "panelSkin.BorderColor = Gold * opacity" in renderer and 'CleanupPolicy.Attempt(NativeGroupRenderer.ClearPanel, CleanupWarning, "native panel");' in hud_preview, "Native rounded passive skin")
require("SummonRosterCounts.Label" in render_state and "rowStep = BuffDuration.RowStep(group.Children, summon," in render_state and "limited ? Limited(layout.Count)" in render_state and "TrySummonRosterLink" in read("Common/Hud/SummonRosterCounts.cs"), "Summon-only counters with explicit uncertainty and truncated roster notice")
require(all(f"public bool Custom{suffix}Enabled {{ get; set; }}" in hud_config and f"List<BuffDefinition> Custom{suffix}Buffs" in hud_config and f"BuffDefinition Custom{suffix}GroupIcon" in hud_config for suffix in ("", "2", "3")), "Three independent opt-in custom groups")
require("EnabledCustomMask" in grouping and "CustomGroupPolicy.OverridesRule" in grouping and "RulePresentation.ResolveEntry(entry, options)" in snapshot and "a.Key.Type.CompareTo(b.Key.Type)" in grouping and "new GroupKey(GroupKind.Custom, \"\", custom, -1)" in grouping, "Deterministic first enabled custom precedence and numbered identity")
require("custom.TryGetValue(groups[i].Key" in visibility and "customId = groups[i].Key.Type" in snapshot, "Per-custom visible metadata isolation")
require("CustomGroupNames.Caption" in hud_state and "NameTokens.Replace" in grouping and all(color in grouping for color in ("6EA8FF", "85D68C", "F6D75B")), "Bounded native color names and localized defaults")
require("string footer = summon ?" in render_state and all(key in read("Common/Hud/SentryRoster.cs") for key in ('L("MinionSlots")', 'L("SentrySlots")', 'player.maxTurrets')) and "slotLines" not in render_state and "int headLines = (parts.Length == 0 ? 0 : 1) + (removalHeading ? 1 : 0);" in render_state and "if (removalHeading) DrawLine(RemovalPreviewPresentation.Heading" in render_state and render_state.index("if (parts.Length != 0)") < render_state.index("if (removalHeading) DrawLine(RemovalPreviewPresentation.Heading") < render_state.index("foreach (string line in titleLines) DrawLine"), "Summon occupancy footer and independently measured rule/removal headings")

require("NormalizeProblems(entry.Mark, entry.Problems)" in grouping and "RulePresentation.ResolveEntry(entry, options)" in grouping and "RulePresentation.NormalizeMark(entry.Mark, entry.Problems)" in render_state and "RulePresentation.NormalizeMark(group.Mark, group.Problems)" in renderer and "RulePresentation.ResolveEntry(entry, options)" in snapshot, "Single normalized rule presentation for child and aggregate")
require('RuleProblem.Unresolved =>' in grouping and '("［" + localize("RuleUnresolved") + "］", red)' in grouping and '(" / " + localize("RuleUnresolvedShort") + "］", amber)' in grouping and "RulePresentation.HeadingParts(group.Mark, problems, L)" in render_state and "Utils.DrawBorderString(batch, part.Text" in render_state, "Explicit measured mixed heading paint segments")
require(all(token in grouping for token in ("ManualCategoryResolved", "PlacementMasked", "RuleProblem.NotApplied", "GroupCaptionHex")) and "decision.Mark == RuleMark.Corrected" in snapshot and "placementMasked={RulePresentation.PlacementMasked(entry, options)}" in snapshot and "problems={group.Problems}" in snapshot, "Resolved classification and overridden display placement tracked independently")
require("GroupCaptionHex(group.IsDebuff)" in render_state and "DrawLine(line, PaintColor(captionHex))" in render_state and "titleMark" not in render_state and "GroupTooltipLayout.TryPlanTextOnly" in render_state and "textOnly: true" in hud_state and "surface + \"-native-fallback\"" in render_state, "Unified group tooltip and independent identity palette")
require("TextEntryActive()" in frame and "PlayerInput.WritingText" in frame and "Main.CurrentInputTextTakerOverride != null" in frame and "focused && !chatting && !textEntry" in compact_policy, "Compact input suspended for all known text editors")
require("texture == null || texture.IsDisposed" in renderer and "var mark = RulePresentation.NormalizeMark(group.Mark, group.Problems);" in renderer, "Guard optional roster texture and reuse aggregate mark")
tooltip_trace = read("Common/Hud/GroupTooltipTrace.cs")
require("GroupTooltipTrace.Observe(group, path" in render_state and "GroupTooltipTrace.Arm(session" in hud_preview and "GroupTooltipTrace.Clear();" in hud_preview and "Maximum = 24" in tooltip_trace and "Elapsed.TotalSeconds >= 45" in tooltip_trace and "state.Seen.Add(key)" in tooltip_trace, "Bounded actual tooltip-route diagnostics")
require("if (compactMode) CloseNow();" in hud_preview and hud_preview.count('StopFrameProbe("preview-switch")') == 3 and "if (CompactActive)" in hud_preview, "Exclusive compact and legacy preview ownership")

# Shared pixel-icon implementation, identical in the two owning mods.
rounded_raw = (root / "Common/UI/RoundedIconGeometry.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "b51802a587a97bd3bd576927d7fc5a72fcd07aaf", "Shared rounded icon RoundedIconGeometry.cs blob")
rounded_raw = (root / "Common/UI/RoundedIcon.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "8a7eefa1d4d0cde286b3da78fa39c757a064b4f5", "Shared rounded icon RoundedIcon.cs blob")
rounded_raw = (root / "docs/rounded_icon_tests.cs.txt").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "a3c36ebe50608b5ff85efd5986c8bde43731909b", "Shared rounded icon rounded_icon_tests.cs.txt blob")
rounded_raw = (root / "docs/test_rounded_icons.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "808127ae3e04f479e83b1b2fad5f70e0b2309d47", "Shared rounded icon test_rounded_icons.py blob")
require("RoundedIcon.DrawFit(batch, texture, bounds" in renderer and "new GroupIconElement(new GroupIcons.Icon(TextureAssets.Buff[id]), false)" in hud_state and "command.Draw(delta, roundIcon: true, iconOpacity: individualOpacity)" in compact and "command.Draw(Vector2.Zero)" in compact and "RoundedIcon.TryDrawNative" in compact, "Scoped rounded group/member/list and committed individual icons")
require(all(token in renderer for token in ("RoundedIcon.DrawRing(batch, pixel, bounds, radius, outline)", "RoundedIcon.DrawRing(batch, pixel, Inset(bounds, 1), radius - 1, Gold * opacity)", "RoundedIcon.DrawRing(batch, pixel, Inset(bounds, 2), radius - 2, outline)", "Color.Black * opacity")), "Black gold black icon border within existing cell")
require("CalamityPrimaryLinks" in snapshot and "reviewedSummonLinks.TryGetValue" in snapshot and "TryDirectPrimaryType" in snapshot and "SummonCountPolicy.TryReadDirectCall" in snapshot and "called.DeclaringType != typeof(ModContent)" in snapshot and "getter.Invoke(" not in snapshot and "new SummonRosterCounts.Counts(player)" in render_state, "Source-reviewed primary slot lower bounds with metadata-only lookup")
roster_counts = read("Common/Hud/SummonRosterCounts.cs")
require("observed.Slots, capacity, !complete" in roster_counts and "SummonCountPolicy.Format(OccupiedSlots, AdditionalUnits, Partial)" in roster_counts and "projectile.owner != player.whoAmI" in roster_counts and "if (value >= 0) return value" not in roster_counts and "count.Value < 0" in read("Common/Hud/SummonCountPolicy.cs") and "label={reading.Label}" in hud_preview and "schema=III-B.4c-slots-v1" in hud_preview, "Live owner slot accounting and explicit bounded diagnostics")

group_icons = read("Common/Hud/GroupIcons.cs")
require(all(token in group_icons for token in ("ItemID.LargeDiamond", "ItemID.LargeSapphire", "ItemID.LargeTopaz", "ItemID.LargeEmerald", "ItemID.LargeAmber", "ItemID.LargeAmethyst", "ItemID.LargeRuby", "UI/Bestiary/Icon_Tags_Shadow", "UI/Bestiary/Icon_Locked", "ModContent.RequestIfExists", "Buff(group.CustomIcon)", "Mod.PlaceholderModIcon")), "Native preset icon mapping and configured custom override")
require("GroupIcons.TryResolve" in renderer and "GroupIcons.TryResolve" in compact and "GroupIcons.TryResolve" in hud_state and "GroupIcons.Load" in hud_preview and 'CleanupPolicy.Attempt(GroupIcons.Clear, CleanupWarning, "group icons");' in hud_preview, "Shared icon selection and precommit asset validation")
require("DrawSummonCounter(batch, count, cell, Color.White" in render_state and
        "DrawCaption(batch, text, cell, color, stepX, stepY)" in renderer and
        "DrawCaption(batch, text, cell, Color.White, pitch, height)" in renderer and
        "DrawCaption(batch, summonSlots, bounds, count, stepX, stepY)" in renderer and
        "NativeGroupRenderer.DrawCaption(command.Batch, command.Text, bounds, command.Color," in compact,
        "Native counters, HUD ratios, both member grids and equipment timers share one renderer")
require("GroupIcons.Draw" in renderer and "GroupIcons.Draw" in group_icons and "GroupIconElement(resolved, group.Key.Kind != GroupKind.Individual)" in hud_state and "new Color(23, 34, 56) * opacity" in group_icons and "RoundedIconGeometry.NextBand" in group_icons, "Shared rounded group backing and independent individual alpha")
require("unknown = Native(\"UI/Bestiary/Icon_Locked\", warn);" in group_icons and 'Native("Buff_Icon"' not in group_icons, "Bestiary Unknown last-resort fallback; explicit native icon wins")
caption = renderer.split("internal static void DrawCaption(", 1)[1].split("private static Rectangle Inset", 1)[0]
require("FontAssets.ItemStack.Value" in caption and "FontAssets.MouseText" not in caption and
        "group.IsSummon ? FontAssets.ItemStack.Value" in renderer and
        "char.IsWhiteSpace(ch)" in caption and "CaptionScale(pitch, strip, width, bottom - top)" in caption and
        "CaptionOffset(strip, top, bottom, scale)" in caption and caption.count("batch.DrawString(") == 1 and
        "const float NativeLabelScale = 0.8f" in shadow and
        "else command.Draw(delta, roundIcon: true, iconOpacity: individualOpacity)" in compact,
        "Native ItemStack size with uniform overflow fit and unchanged vanilla timer replay")
require(all(token in compact for token in ("EquipmentHash", "IL_Main_DrawInventory", "EquipmentLayoutAccepted(samples, EquipmentLayoutCompatibility, ExperimentalEquipmentLayout)", "EquipmentCellFits", "EquipmentCounterHeight", "unreviewed-equipment-transform", "unreviewed-equipment-duration", "iconOpacity: individualOpacity")) and "NeedsPreflight" in frame and "equipmentPreflightEvents++ < 32" in frame and "StartFrameProbe(true, true)" in read("Common/Hud/BuffHudPreviewCommand.cs"), "Independent equipment transaction and passive preflight")
require(all(token in hud_config for token in ("public int GroupOpacity = 75;", "public int TooltipOpacity = 75;", "public int IndividualOpacity = 100;")) and "config.TooltipOpacity" in render_state and "config.IndividualOpacity" in render_state and "config.IndividualOpacity" in group_icons and "GroupTooltipLayout.TopPadding" in render_state and "VerticalPadding" in tooltip_layout, "Three alpha controls and optical top inset")
require(all(token in compact for token in ("NativeCompactPolicy.ReviewedEquipmentHook(identity)", "mod.Code == assembly", "method.Module.ModuleVersionId", "method.MetadataToken", "SHA256.HashData(bytes)", "if (!NativeCompactPolicy.TryExtensionScope(mode, catalogPath, rejected == null))", "kind=detour reviewed=", "kind=il reviewed=")) and all(token in compact_policy for token in ("On_Main_DrawInventory", "PatchDrawInventory", "h.AssemblyMatches", "chest >= -5")) and "equipmentMode && method == outer" in compact and "IsEquipmentCompact && !NativeCompactPolicy.EquipmentStorageClear(Main.LocalPlayer.chest)" in frame and "SessionContextBlock() == null" in frame, "Owner and method equipment allowlist, full diagnostics and storage isolation")
require("?? CapacityPolicy.Default" in mod, "Config-null fallback matches fresh default")
require("new Texture2D(" not in group_icons and ".Dispose(" not in group_icons, "No owned or copied native texture resources")

standard = root / "docs/development_standard.md"
expected_hash = "56dff19095ba719e3a43718a3c63a7dfd52f1a46"
if not args.source_only or args.final:
    require(standard.is_file(), "Run docs/sync_development_standard.py first")
    if standard.is_file():
        raw = standard.read_bytes()
        actual_hash = hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest()
        require(actual_hash == expected_hash, f"Canonical five-mod standard blob: expected {expected_hash}, got {actual_hash}. Check branch/upstream and run python docs/normalize_text.py; do not bypass this check.")
else:
    print("SOURCE-ONLY: shared standard not checked; not an actual release check.")
# Publication preparation: preserve core evidence and check final selected assets.
def git_blob(raw):
    return hashlib.sha1(b"blob " + str(len(raw)).encode("ascii") + b"\0" + raw).hexdigest()

readme = read("README.md")
require("version-v" + build.get("version", "") + "-" in readme and "id=3854022157" in readme,
        "README tracked version badge and real Workshop identity")
require("docs/*" in build.get("buildIgnore", "").split(", ") and
        "description_workshop.txt" in build.get("buildIgnore", "").split(", "),
        "Documentation excluded from package")
for rel in ("description.txt", "description_workshop.txt", "CHANGELOG.md", "changelog.txt",
            "RELEASE_NOTES.md", "docs/releases/README.md", "docs/screenshots/README.md",
            "THIRD_PARTY_NOTICES.md"):
    require(bool(read(rel).strip()), "Nonempty publication document " + rel)
require("THIRD_PARTY_NOTICES.md" in readme and "docs/references.md" in readme,
        "Third-party provenance linked")
require("Capacity development milestone" in read("CHANGELOG.md") and
        "Minion priority candidate" in read("CHANGELOG.md"), "Historical development changelog retained")
historical = root / "docs/releases/development_1.0.0_2.0.0.md"
require(historical.is_file() and git_blob(historical.read_bytes()) ==
        "624621928dd9f0061c79541b607f9512f0e2eb4a", "Historical notes retained exactly")
manifest = root / "docs/joint_release_manifest.json"
require(manifest.is_file() and git_blob(manifest.read_bytes()) ==
        "8ebe923942c22512eb3223e9e79f8adaac5d610e", "Immutable accepted-core authored manifest")
for rel, expected_blob in {
    "icon.png": "cf14505d16ddf9ed66485766dbd17ef5ea04219b",
    "icon_small.png": "821d0e38ab76febcc034245a780608a2c163059f",
    "icon_workshop.png": "39a2592c209df7d5f9bdde1b9cbdc59c4c1e6169",
}.items():
    p = root / rel
    require(p.is_file() and git_blob(p.read_bytes()) == expected_blob, "Official Icon v3 bytes " + rel)
require("icon.png" in readme and "icon_workshop.png" in readme, "README artwork references")
# Collection artwork. Pin the approved static fallbacks alongside the shared inventory.
for collection_rel, collection_blob in {
    "docs/assets/collection/background.png": "de2474f5700e0f4a94ac1f25da7964d45db5b3a5",
    "docs/assets/collection/cover.png": "a16c216330697d328bf1c081a5a24a041f7a76ee",
    "docs/assets/divider/cover.png": "5a9086e2d60300bbc9cb186fa17b07a5436d8923",
    "docs/assets/collection/cover/title/en.png": "41f00cca5420d779b608b8431eff90d81516c609",
    "docs/assets/collection/cover/title/slogan.png": "c009f0f86f3ee97368f966db5d2a40e24b5bd2ef",
    "docs/assets/collection/cover/title/zh.png": "4977fae05319efd760ef102646e67795782a31fb",
}.items():
    collection_path = root / collection_rel
    collection_raw = collection_path.read_bytes() if collection_path.is_file() else b""
    require(hashlib.sha1(b"blob " + str(len(collection_raw)).encode() + b"\0" + collection_raw).hexdigest() == collection_blob, "Collection artwork bytes: " + collection_rel)
require(not (root / "assets/collection").exists() and not (root / "screenshots").exists(), "Collection/screenshot paths under docs")
# Pin the gallery index, archive and both languages to the reviewed crops.
require(hashlib.sha256((root / "docs/screenshots/manifest.json").read_bytes()).hexdigest() ==
        "82abe977042079078d69ee08b0b33908fd136e81bb81d4de23fe28cd95089d3d", "Reviewed screenshot manifest")
workshop_text = read("description_workshop.txt")
workshop_path = root / "description_workshop.txt"
workshop_bytes = max(workshop_path.stat().st_size if workshop_path.is_file() else 0,
                     len(workshop_text.replace("\n", "\r\n").encode("utf-8")) + 3)
require(workshop_bytes < 8000, f"Workshop UTF-8 budget: {workshop_bytes}/8000")
tags = []
balanced = True
for match in re.finditer(r"\[(/?)(h1|h2|b|i|list|hr|url)(?:=[^\]]+)?\]", workshop_text):
    closing, tag = match.groups()
    if closing:
        if not tags or tags.pop() != tag:
            balanced = False
            break
    else:
        tags.append(tag)
require(balanced and not tags, "Workshop BBCode tag balance")
if args.final:
    require(audit_release_version(build, "SummonBuffManager", final=True), "Final intended build version")
    print("NOTE: Static checks only; package validation, submission and public availability are separate.")
    for name, dims in (("icon.png", (80, 80)), ("icon_small.png", (30, 30)), ("icon_workshop.png", (512, 512))):
        p = root / name
        require(p.is_file(), "Missing final asset: " + name)
        if p.is_file():
            raw = p.read_bytes()
            require(raw.startswith(b"\x89PNG\r\n\x1a\n") and struct.unpack(">II", raw[16:24]) == dims, "PNG size: " + name)
require("public bool Enabled = true;" in hud_config and "internal bool NativeIntegration => Enabled;" in hud_config and 'JsonProperty("NativeIntegration",' in hud_config and "HudGroupingPolicy.HudEnabled(Enabled, legacyNative)" in hud_config and all(token in hud_preview for token in ("UpdateNativeIntegration();", "NativeCompactPolicy.AutomaticScope", "autoRejected.TryGetValue", 'StopFrameProbe("context-switch")', "autoOwned = automatic", "PauseNativeIntegration()", "RetryNativeIntegration()", "ReadQoTHide()", "native-context", "NativeStatus()")) and "automaticMode && compact.RecoverCollision()" in frame and "NativeCompactPolicy.PassiveDue" in frame and "collisionRestored = NativeCompactPolicy.RetryCollision(reason, EquipmentLayoutCompatibility)" in compact and 'reason == "ambiguous-native-coordinate"' in compact_policy and "PassiveRetryMilliseconds = 1000" in compact_policy, "Default-on automatic scoped ownership, passive collision recovery and status")
for lang in ("en-US", "zh-Hans"):
    require(all(token in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson") for token in ("Enabled:", "NativeStatus:", "NativeStateArmed:", "NativeStateActive:", "NativeStateSuspended:", "NativeStateRejected:", "NativeStateStopped:", "NativeRejected:", "NativeRetry:")), f"{lang}: automatic integration status and control")
require("NativeCompactPolicy.OrderNeedsPreflight(equipmentReady, observedNativeOrder, order)" in frame and "preflight-evidence nativeOrder=" in frame and "ready && previous.HasValue && previous.Value != current" in compact_policy and "nativeOrder={config.NativeOrder}" in hud_preview and "lastDebugKey.Value == key && now < nextDebugSample" in hud_preview and "(!config.Enabled && CompactActive)" in hud_preview, "Order-only passive revalidation and debug context evidence")
for lang in ("en-US", "zh-Hans"):
    require(not re.search(r'^\s*(NativeStatus|NativeRejected):\s*"', read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson"), re.M), f"{lang}: native status serializer-canonical text")
management = read("Common/Hud/GroupManagementPanel.cs")
management_layout = read("Common/Hud/GroupManagementLayout.cs")
require(all(token in compact for token in ("if (automaticMode) management = new GroupManagementPanel(log)", "management?.Toggle(group.Key)", "management?.DrawCommitted", "CloseManagement(reason)", 'CloseManagement("preflight")', 'CloseManagement("dispose")')) and "compact.ReserveManagementInput()" in frame and "compact?.CloseManagement" in frame and "GroupManagementLayout.Rows" in management and "GroupManagementLayout.EndRow" in management and "GroupManagementLayout.TryPlace" in management and "PlayerInput.LockVanillaMouseScroll" in management and "BuffHudPreviewState.ShowBuffTooltip" in management and "GroupKey?" in management and all(token not in management + management_layout for token in ("DelBuff(", "TryRemovingBuff(", "BuffLoader.RightClick(", "new Hook(", "buffType[", "buffTime[")), "Committed automatic management panel, whole rows and request-only input")
for lang in ("en-US", "zh-Hans"):
    require(all(token in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson") for token in ("CompactManageHint:", "ManagementCancelHint:", "ManagementBanner:", "ManagementUnknown:")), f"{lang}: management localization")
require("ReviewedQoTEquipmentHook" in compact_policy and "qotLayout == 1 && qotClick == 1" in compact and "EquipmentLayoutCompatibility" in compact and "EquipmentLayoutAccepted(" in visibility and "experimentalEquipment" in visibility and "CompatibilityMode = HudCompatibilityMode.Default;" in hud_config and "observedLayoutCompatibility" in frame and "equipment-layout-reuse=" in compact and "sections.Length > 1" in management_layout and 'new UIAutoScaleTextTextPanel<string>("X", 1f)' in management and "RoundedThumb(batch" in management, "Reviewed QoT coordinate-only reuse and management polish")
for lang in ("en-US", "zh-Hans"):
    require("CompatibilityMode:" in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson"), f"{lang}: ownership mode localization")
for lang, full_name in (("en-US", "Quality of Terraria"), ("zh-Hans", "更好的体验")):
    localization_text = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(full_name in compact_policy and not re.search(r'(?<![A-Za-z0-9_])QoT(?![A-Za-z0-9_])', localization_text), f"{lang}: full Quality of Terraria display name via catalog, no player-visible abbreviation")
require("LegacyExperimental" in hud_config and "ReviewedQoTEquipment" in compact and "EquipmentLayoutAccepted" in compact_policy and "includeVeto: true" in compact_policy and "retryReason" in frame and "PostUpdateInput()" in hud_preview and "Main.GetInputText(query)" in management and "Main.CurrentInputTextTakerOverride" in management and "TextureAssets.Trash" in management and "GroupManagementLayout.MatchesSearch" in management and "RoundedThumb" in management, "Scoped layout recovery, storage and owned native search")
for lang, warning in (("en-US", "Use at your own risk"), ("zh-Hans", "后果自负")):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(token in loc for token in ("CompatibilityMode:", "ManagementSearch:", "ManagementClearSearch:", "ManagementNoResults:", warning)), f"{lang}: experimental layout and management search localization")
require("ListInset(panel.Width)" in management and "listX + j * GroupManagementLayout.Pitch" in management and "listX + listWidth + GroupManagementLayout.TrackGap" in management and "ListWidth(int width)" in management_layout and "CenteredRowInset" not in management, "Centered list block and fixed top-left row alignment")
require("CompatibilityMode = HudCompatibilityMode.Default;" in hud_config and "MigrateCompatibility" in hud_config and "ResolveSavedMode" in hud_config and "HudCompatibilityMode.NativeFirst" in compact_policy and "HudCompatibilityModeConverter" in hud_config and "ParseSavedMode" in compact_policy and "Conservative = 0, Default = 3, NativeFirst = 4" in compact_policy and "Unexpected A.1 compatibility consolidation cases: {passed}/12" in read("docs/native_hud_layout_tests.cs.txt"), "Three-mode ownership default and explicit legacy name/number migration")
require(hud_config.count("[ColorNoAlpha]") == 3 and hud_config.count('[DefaultValue("")]') == 3 and "CustomGroupNames.EditText" in hud_config and "CustomGroupNames.Stored" in hud_config and "CustomColorHex = config.CustomColorHex(customId)" in snapshot and "CustomColorHex = source.CustomColorHex" in visibility and "group.CustomColorHex" in hud_state and "ChatManager.DrawColorCodedStringWithShadow" in management, "Localized defaults and independent native RGB palettes")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(f"Custom{suffix}GroupColor:" in loc for suffix in ("", "2", "3")), f"{lang}: custom title palettes")
cancellation = read("Common/Hud/NativeBuffCancellation.cs")
duration = read("Common/Hud/BuffDuration.cs")
require("Main.TryGetBuffTime(entry.Slot, out ticks) && ticks > 2" in duration and
        "OwnStatusPolicy.LiveSlot" in duration and "Language.ActiveCulture" in duration and
        "BuffDuration.TryRead(player, entry" in hud_state and
        all("NativeGroupRenderer.DrawDuration" in s and "BuffDuration.RowStep" in s for s in [render_state, management]),
        "Live native durations on both member grids and individual tooltips")
require("interactive && hud.ShowUsageHints && NativeBuffCancellation.CanOfferCancel" in hud_state and
        "interactive: management != null" in compact and "interactive: allowInteraction" in management and
        "Resolve(player, entry.Type) == entry.Slot" in cancellation and
        "BuffID.LeafCrystal" in cancellation and "BuffID.SoulDrain" in cancellation and
        "BuffLoader.RightClick(" not in cancellation.split("internal static void Request(")[0],
        "Read-only cancel hint respects native exclusions, interaction and unique live slot")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(loc.count("\n\t" + key + ":") == 1 for key in ("TimeLeft", "CancelHint")), f"{lang}: member timer and cancellation hints")
require(all(token in cancellation for token in ("BuffLoader.RightClick(type, slot)", "Main.TryRemovingBuff(slot, type)", "Resolve(player, type) != slot", "Main.debuff[type]", "config.NativeIntegration", "NativeCompactPolicy.AutomaticScope", "native-dispatched", "native-veto")), "Native local cancellation authority and callback revalidation")
require(cancellation.index("BuffLoader.RightClick(type, slot)") < cancellation.index("Resolve(player, type) != slot") < cancellation.index("Main.TryRemovingBuff(slot, type)"), "Native veto and fresh slot precede removal")
require("NativeBuffCancellation.Request(target, equipmentMode, log)" in compact and "pendingCancellation = PresentHover" in compact and "CanDispatchCancellation(management != null" in compact and "CanDispatchCancellation(true, true, allowInteraction && !searchFocused, right)" in management and "return request && !searchFocused ? hovered : null;" in management and "schema=III-B.3b scope=" in hud_preview, "Committed right-click request only")
for path in root.rglob("*.cs"):
    if any(part.lower() in ignored_source_dirs for part in path.relative_to(root).parts[:-1]):
        continue
    if path.relative_to(root).as_posix() != "Common/Hud/NativeBuffCancellation.cs":
        source = path.read_text(encoding="utf-8")
        require("Main.TryRemovingBuff(" not in source and "BuffLoader.RightClick(" not in source, f"Native cancellation dispatch isolated: {path.name}")
require("ShouldUseOwnerSections(group)" in management and "group.Key.Kind == GroupKind.Ordinary && HasMultipleOwners(group.Children)" in management_layout and "row.Owner != null" in management and "OwnerSectionName" in hud_state and "bool byOwner = false" in management_layout and "Color.Black * background, Color.White * background" in management and "searchX += Math.Max" in management, "Owner sections, centered placeholder and standard scrollbar")
accounting = read("Common/Hud/SummonAccountingDiagnostic.cs")
require("Dump(includeAccounting: false, armTooltip: false)" in hud_preview and "internal bool Dump() => Dump(includeAccounting: true);" in hud_preview and "if (includeAccounting)" in hud_preview and "SummonAccountingDiagnostic.Run(player, config, groups" in hud_preview, "Explicit accounting dump only")
require(all(token in accounting for token in ("projectile.owner != player.whoAmI", "projectile.minionSlots", "player.slotsMinions", "player.maxMinions", "RowLimit = 256", "ReplaySamples = 8", "Stopwatch.GetTimestamp()", "GC.GetAllocatedBytesForCurrentThread()", "mode=synchronous-replay")), "Bounded read-only accounting and replay evidence")
entry_trace = read("Common/Hud/SummonEntryTrace.cs")
require("public override void PostUpdateEverything()" in hud_preview and "public override void OnWorldLoad()" in hud_preview and 'FinishEntryTrace("world-unload", false)' in hud_preview and "nextEntryTraceSeconds = entryTraceSequence = 0" in hud_preview and "Dump(includeAccounting: true, armTooltip: false)" in hud_preview, "One-shot entry trace lifecycle")
require(all(token in entry_trace for token in ("p.owner != player.whoAmI", "SummonEntryTracePolicy.Expired", "SummonEntryTracePolicy.CanRecord", "dropped=", "Main.GameUpdateCount", "player.slotsMinions", "p.minionSlots")), "Bounded local entry evidence")
# Preserve native cleanup priority; entry trace flushing must follow existing teardown.
entry_unload = re.search(r'public override void OnWorldUnload\(\)\s*\{(?P<body>.*?)\n    \}', hud_preview, re.S)
require(entry_unload is not None and re.search(r'^\s*StopFrameProbe\("world-unload"\);.*?GroupTooltipTrace\.Clear\(\);.*?FinishEntryTrace\("world-unload", false\), CleanupWarning, "entry trace"\);\s*$', entry_unload.group("body"), re.S) is not None, "Native teardown precedes entry trace flush")
# Native color editor and opt-in named admission; preserve strict path and teardown.
color_editor = read("Common/Hud/CustomTitleColorElement.cs")
require(hud_config.count("[CustomModConfigItem(typeof(CustomTitleColorElement))]") == 3 and "SwatchSize = ConfigControlFrame.Size, RightInset = 10, HeaderHeight = NativeCustomEditorLayout.HeaderHeight" in color_editor and "ConfigControlFrame.Draw" in color_editor and "PrimitiveRangeElement<byte>" in color_editor and "RegisterScalarEditor" in mod, "Native right-aligned RGB preview and optional LMC scalar registration")
require(re.search(r"\[DefaultValue\(true\)\]\s*\[BackgroundColor\(101, 70, 50, 224\)\]\s*\[TooltipArgs\(NativeCompactPolicy.TrustedCatalogCommand\)\]\s*\[CustomModConfigItem\(typeof\(TrustedCatalogElement\)\)\]\s*public bool TrustedHudHookAllowlist = true;", hud_config) is not None and "NamedOuterHook" in compact_policy and "AdmitOuterHook" in compact_policy and "method == outer && (NativeCompactPolicy.AdmitOuterHook" in compact and "h.AssemblyMatches" in compact_policy and "EquipmentLayoutAllowed" in compact_policy and "ExperimentalEquipmentAllowed" in compact_policy and "EquipmentLayoutAllowed(equipmentScope, compatibility) && experimental" in compact_policy and "compact.TrustedHudHookAllowlist !=" in frame and 'StopFrameProbe("compatibility-changed")' in hud_preview, "Scoped trusted hook admission and independent equipment layout hierarchy")
name_editor = read("Common/Hud/CustomTitleNameElement.cs")
require(hud_config.count("[CustomModConfigItem(typeof(CustomTitleNameElement))]") == 3 and "config = (BuffHudConfig)Item" in name_editor and "owner.config.CustomCaption(owner.id, owner.Value)" in name_editor and "owner.config.CustomColor(owner.id)" in name_editor and "Main.GetInputText(draft)" in name_editor and "owner.Value = draft;" in name_editor and "ChatManager.DrawColorCodedStringWithShadow" in name_editor and "TextDisplayFunction = ()" not in color_editor and "TextDisplayFunction = ()" not in name_editor and "typeof(CustomTitleNameElement), typeof(string)" in mod, "Pending config title palette and registered native/LMC name editor")
require("Equipment & Vanity Switch 装备与时装切换器 (3854015368|EquipmentVanitySwitch)" in compact_policy and "NativeCompactPolicy.ExtendedLayout(EffectiveMode)" in compact and "NativeCompactPolicy.ExtendedLayout(compact.EffectiveMode)" in frame, "Published EVS catalog ID and retained internal identity; promoted Default execution")
require("TrustedCatalogOwner" in compact_policy and "CatalogKeys.Contains" in compact_policy and "TrustedOuterOwner(identity, trustedOwners, log)" in compact and "GetPublishIdLocal" in compact and "mod.Code == assembly" in compact and "NativeCompactPolicy.OwnLayout(EffectiveMode)" in compact and "NativeCompactPolicy.ReflowLayout(EffectiveMode)" in compact, "Single catalog local identity and generic equipment-only geometry")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    allowlist_loc = loc.split("TrustedHudHookAllowlist: {", 1)[1].split("CompatibilityMode: {", 1)[0]
    require(allowlist_loc.count("{0}") == 1 and "Quality of Terraria" not in allowlist_loc and "Zenith Armor" not in allowlist_loc, f"{lang}: dynamic catalog tooltip without duplicated list")
    mode_loc = loc.split("\t\tCompatibilityMode: {", 1)[1].split("\t\tNativeOrder: {", 1)[0]
    modes = loc.split("\tHudCompatibilityMode: {", 1)[1].split("\n\t}", 1)[0]
    safe = modes.split("Conservative: {", 1)[1].split("Default: {", 1)[0]
    default = modes.split("Default: {", 1)[1].split("NativeFirst: {", 1)[0]
    experimental = modes.split("NativeFirst: {", 1)[1]
    is_zh = lang == "zh-Hans"
    maintenance = "[c/7DDC9B:［持续更新］]" if is_zh else "[c/7DDC9B:［Continuously updated］]"
    risk = "[c/FF6E6E:［风险自负］]" if is_zh else "[c/FF6E6E:［Use at your own risk］]"
    def first_tooltip_line(block):
        return block.split("'''", 2)[1].strip().splitlines()[0].strip()
    def exact_label(block, value):
        # The native serializer may keep or remove optional quotes.
        return any(line.strip() in ("Label: " + value, 'Label: "' + value + '"')
                   for line in block.splitlines())
    require(exact_label(allowlist_loc, "[c/7DDC9B:" + ("启用受信任 HUD Hook 白名单" if is_zh else "Enable trusted HUD Hook allowlist") + "]") and
        first_tooltip_line(allowlist_loc) == maintenance and "[c/FF6E6E:" not in allowlist_loc and "[c/FF9696:" not in allowlist_loc,
        f"{lang}: green maintenance catalog on ordinary row")
    require(first_tooltip_line(mode_loc) == risk and mode_loc.count("[c/FF6E6E:") == 1 and
        exact_label(mode_loc, "HUD 兼容模式" if is_zh else "HUD compatibility mode") and
        exact_label(safe, "[c/7DDC9B:" + ("安全模式" if is_zh else "Safe mode") + "]") and
        exact_label(default, "[c/E3C989:" + ("默认模式" if is_zh else "Default mode") + "]") and
        exact_label(experimental, "[c/FF9696:" + ("实验性兼容" if is_zh else "Experimental compatibility") + "]") and
        first_tooltip_line(experimental) == risk and "[c/FF6E6E:" not in safe + default and
        "[c/FF9696:" not in safe + default,
        f"{lang}: mixed-risk parent heading and green/gold/red mode choices")
    excluded = loc.split("\t\tNativeOnly: {", 1)[1].split("\n\t\t}", 1)[0]
    require(exact_label(excluded, "排除仆从" if is_zh else "Excluded minions"),
        f"{lang}: exclusion label with stable NativeOnly identity")

for lang in ("en-US", "zh-Hans"):
    require("TrustedHudHookAllowlist:" in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson"), f"{lang}: named allowlist localization")
require("armed-next-world seconds={seconds}" in hud_preview and "state={EntryTraceStatus()} finalDumpOk={ok}" in hud_preview and "admission={admission}" in compact, "Explicit entry status and reviewed versus named hook admission evidence")
require("LayoutRejectionCanRetry(layoutRejection)" in hud_preview and "autoRejected.Remove(rejectedScope)" in hud_preview and "observedLayoutSettings.Value != layoutSettings" in hud_preview and "catalog-owner={identity.Mod} workshopId={workshopId} trusted={trusted}" in compact, "Effective layout settings recover only observed geometry rejections, catalog evidence")
icon_policy = read("Common/Hud/GroupIconPolicy.cs")
require(re.search(r"\[DefaultValue\(false\)\]\s*\[BackgroundColor\(101, 70, 50, 224\)\]\s*public bool UseGemGroupIcons;", hud_config) is not None and all(token in group_icons for token in ("UI/IconEverythingAnimated", "GroupIconPolicy.AchievementKeys", "GroupIconPolicy.FirstAvailable", "GroupIconPolicy.Semantic", "GroupIconPolicy.CustomGemIndex", "GroupIconPolicy.ZenithFrame", "customGems[1]", "customGems[2]", "customGems[3]")) and "lastGemIcons != config.UseGemGroupIcons" in hud_state and "x.CustomColorHex == y.CustomColorHex" in hud_state, "Native semantic icons, optional gem mode, palette and theme refresh")
require("useGems ? SemanticGroupIcon.None" in icon_policy and "gameTick / 6UL" in icon_policy and "Main.rand." not in group_icons and group_icons.index("icon = Buff(group.CustomIcon)") < group_icons.index("customGems.TryGetValue") < group_icons.index("icon = new(unknown)"), "Explicit custom override, bounded deterministic animation, safe fallback")
require('SemanticGroupIcon.Placeable => new[] { "BENCHED" }' in icon_policy and "ItemID.BewitchingTable" not in group_icons and "semantic[SemanticGroupIcon.Placeable] =" not in group_icons, "Buff stations use the native Benched achievement icon")
for lang in ("en-US", "zh-Hans"):
    require("UseGemGroupIcons:" in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson"), f"{lang}: optional gem icon theme localization")
require(mod.count('lmc.Call("RegisterTextPalette"') == 3 and "ConfigControlFrame.Draw" in name_editor and "Size = 22, Border = 2" in read("Common/UI/ConfigControlFrame.cs"), "Three optional linked palettes and rounded native control frame")
require("TrustedPageSize = 12" in compact_policy and 'TrustedCatalogCommand = "/sbmhud trusted [page]"' in compact_policy and "NativeCompactPolicy.TrustedCatalog.Split" in read("Common/Hud/BuffHudPreviewCommand.cs"), "Bounded paged catalog from the single admission source")
require(all(token in icon_policy for token in ('"SLAYER_OF_WORLDS"', '"YOU_AND_WHAT_ARMY"', '"ALL_TOWN_SLIMES", "INTERDIMENSIONAL_RECYCLING", "PET_THE_PET"', '"INTERDIMENSIONAL_RECYCLING", "PET_THE_PET"', '"LUCKY_BREAK"', '"MATCHING_ATTIRE"', '"GET_TERRASPARK_BOOTS"')) and "candidate => candidate.Valid" in group_icons and "ItemID.JunimoPetItem" not in group_icons and "ItemID.SlimeStaff" not in group_icons and group_icons.index("semantic.TryGetValue") < group_icons.index("presets.TryGetValue(group.Key.Kind"), "Ordered validated achievement chains then corresponding gem")
require('SemanticGroupIcon.Sentries => new[] { "DEFEAT_OLD_ONES_ARMY_TIER3" }' in icon_policy and
        "Unexpected sentry icon cases: {passed}/3" in read("docs/native_hud_layout_tests.cs.txt"),
        "Sentry preset resolves the registered Hero of Etheria achievement")
require(name_editor.count("bounds.Center.X - size.X * scale / 2f") == 2 and name_editor.count("bounds.Center.Y - lineHeight * scale / 2f + NativeCustomEditorLayout.TextOpticalOffset") == 2, "Centered native raw and rich name input")
require(all(token in read("Common/Hud/NativeCustomEditorLayout.cs") for token in ("HeaderTop = 14, LabelBandHeight = 22, BandGap = 4", "HeaderHeight = HeaderTop + LabelBandHeight + BandGap", "BottomInset = 4, TextInset = 2, TextOpticalOffset = 2", "InputBandHeight = 26, ChannelHeight = 66", "TextScale = 0.76f", "Math.Max(InputBandHeight")) and "input.RequiredHeight" in name_editor and "NativeCustomEditorLayout.RequiredNameHeight(lineHeight, ConfigControlFrame.Border)" in name_editor and name_editor.count("width / size.X : NativeCustomEditorLayout.TextScale;") == 2 and "NativeCustomEditorLayout.BottomInset" in name_editor and "NativeCustomEditorLayout.BottomInset" in color_editor and "NativeCustomEditorLayout.LabelBandHeight - SwatchSize" in color_editor, "Compact LMC-aligned owned native custom editor geometry")
require("TooltipFunction = ()" in read("Common/Hud/TrustedCatalogElement.cs") and "NativeCompactPolicy.TrustedCatalog.Split" in read("Common/Hud/TrustedCatalogElement.cs") and 'lmc.Call("RegisterTooltipCatalog"' in mod and "Keys.PageUp" in read("Common/UI/TooltipCatalogPager.cs") and "Keys.PageDown" in read("Common/UI/TooltipCatalogPager.cs"), "Actual hover-only native and LMC catalog pagination")
runtime_profile = read("Common/Hud/HudRuntimeProfile.cs")
require("HudRuntimeProfile.Begin(HudRuntimeProfile.Path.Snapshot)" in snapshot and "BuffSnapshot.CaptureLive(" in frame and "BuffSnapshot.CaptureLive(" in compact and "BuffSnapshot.CaptureLive(" in render_state and "BuffSnapshot.CaptureLive(" in hud_state and "HudRuntimeProfile.Begin(HudRuntimeProfile.Path.RosterMember)" in roster_counts and "BuffSnapshot.Capture(player, config)" in accounting, "Real production call-site sampling separate from explicit replay")
require("HudRuntimeProfile.Active" in hud_preview and "nextEntryTraceSeconds != 0 || !HudRuntimeProfile.Start(seconds)" in hud_preview and 'StopRuntimeProfile("world-unload")' in hud_preview and "HudRuntimeProfile.Expired" in hud_preview and "current = null;" in runtime_profile and "this.profileSession = profileSession;" in runtime_profile and "Environment.CurrentManagedThreadId" in runtime_profile and "Limit = 8192" in read("Common/Hud/HudRuntimeProfilePolicy.cs"), "Bounded opt-in main-thread profiling and independent lifecycle")
trace_analysis = read("docs/analyze_summon_trace.py")
require(all(token in trace_analysis for token in ("ROW_LIMIT = 4096", "SAMPLE_LIMIT = 7200", "GAP = 2", "dropped rows", "missing initial baseline", "repeated-isolated", "conflicted", "no automatic mapping")), "Offline bounded candidate evidence from existing ENTRY trace; no gameplay authority")
require("const int expected = 213;" in read("docs/buff_grouping_tests.cs.txt") and "if (passed != expected)" in read("docs/buff_grouping_tests.cs.txt"), "Exact grouping count gate")
require("EmptyRuleSet" in snapshot and "AnyOwned(candidates, player.ownedProjectileCounts)" in snapshot and "source.OrderBy(e => e.Slot)" in grouping and "BuffGrouping.BuildOrdered(entries, options)" in snapshot and "return Build(source, options)" in grouping and ".GroupBy(" not in grouping, "Allocation reduction without cross-frame cache")
require("ReviewedComplex" in roster_counts and 'ModLoader.HasMod("CalamityMod")' in roster_counts and 'ModLoader.HasMod("StarsAbove")' in roster_counts and "SummonRosterCounts.ClearReviewedLinks()" in snapshot and "projectile.GetType().FullName == clr" in roster_counts and all(token in roster_counts for token in ("SummonCountPolicy.PolePairs", "SummonCountPolicy.LilyPair", "SummonCountPolicy.FoxTier", "projectile.minion && !projectile.sentry")), "Registered type and read-only complex summon shape validation")
require(all("DrawLabel = false;" in editor and "TextDisplayFunction()" in editor and "dimensions.Y + 12f" in editor for editor in (name_editor, color_editor)), "Scoped padded native labels, native panel and tooltip retained")
require("SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions" in roster_counts and "VerifiedAdditional" in roster_counts and "KnownStaffPair" in roster_counts and "StaffMinionSlotsRequired" in roster_counts, "Matched weapon and projectile pair and remaining free-slot units")
require("command-status={status}" in hud_preview and "rejected seconds={seconds}" in hud_preview, "Opt-in profile command evidence")
require("TooltipCatalogPage.Decorate" in read("Common/UI/TooltipCatalogPager.cs") and "GetPublishIdLocal" in read("Common/UI/TooltipCatalogPager.cs") and "mod.DisplayName" in read("Common/UI/TooltipCatalogPager.cs") and "page.Render(display)" in read("Common/UI/TooltipCatalogPager.cs"), "Identity-separated local rich catalog names")
require('3854015368UL => "EquipmentVanitySwitch"' in read("Common/UI/TooltipCatalogPager.cs"), "Published EVS rich-text local alias")
require("GroupKind.Mod => OwnerTitle(group.Key.Owner)" in hud_state and "BuffHudPreviewState.OwnerTitle(row.Owner)" in management and "BuffHudPreviewState.OwnerSectionName(entry.Owner)" in management, "Rich owner captions with plain search identity")
require("HudRuntimeProfilePolicy.ParseCommand(args, out int seconds)" in read("Common/Hud/BuffHudPreviewCommand.cs") and "command-action={action}" in read("Common/Hud/BuffHudPreviewCommand.cs") and "CommandAction.Invalid" in read("Common/Hud/HudRuntimeProfilePolicy.cs"), "Explicit opt-in profile dispatch and command evidence")
# E.4-r1: keep cleanup independent and preserve native safety gates.
cleanup = read("Common/CleanupPolicy.cs")
require(all(t in cleanup for t in ("try { action(); return true; }", "catch (Exception ex)", "return false;")) and
        all(t in frame for t in ("finished = true;", "scoped = false;", "outer = icon = pre = null;", "oldCompact?.Dispose()")) and
        all(t in hud_preview for t in ("teardownFailed = true;", "if (teardownFailed)", "CleanupPolicy.Attempt(CloseNow", "CleanupPolicy.Attempt(OnWorldUnload")) and
        "CleanupPolicy.Attempt(() => CloseManagement" in compact and "disposed = failed = true;" in compact and
        "if (disposed) return;" in hook and "staffHook && !fifoConflict" in system,
        "E.4-r1 isolated teardown and inert detached callbacks")
count_policy = read("Common/Hud/SummonCountPolicy.cs")
require("totalSlots, scanValid" in roster_counts and "else scanValid = false;" in roster_counts and
        "SummonCountPolicy.ValidSlotWeight" in roster_counts and "scanValid && capacity >= 0" in count_policy and
        "Math.Min(player.buffType.Length, player.buffTime.Length)" in roster_counts and
        "SummonCountPolicy.LiveClaim(player.buffType, player.buffTime" in roster_counts and "times[slot] > 0" in count_policy,
        "E.4-r1 reliable budget and active claim guards")
require("capacityCheckedConfig = config;" in system and "capacityCheckedRevision = revision;" in system and
        "capacityCheckedConfig = null;" in system and "capacityCheckedRevision = -1;" in system and
        "ReferenceEquals(config, resolvedConfig)" in system and "resolvedRevision = revision;" in system and
        "CapacityCheckPolicy.ShouldCheck" in system,
        "E.4-r1 independent capacity observation")
catalog_text = compact_policy.split("internal const string TrustedCatalog =", 1)[1].split("internal const string TrustedCatalogCommand", 1)[0]
catalog_ids = re.findall(r"\((\d+)(?:\|[^)]*)?\)", catalog_text)
# Compare the runtime keys against the linked additions and the published build pins.
addition_rows = re.findall(r"(?m)^\| [^\n]+? \| `([^|`]+)` \| ([0-9.]+) \| \[(\d+)\]\(https://steamcommunity\.com/sharedfiles/filedetails/\?id=(\d+)\) \|$",
                           read("docs/trusted_hud_catalog.md"))
reviewed = read("Common/Hud/ReviewedHudCopies.cs")
require(len(addition_rows) == len({row[2] for row in addition_rows}) == 24 and
        all(wid == linked and wid in catalog_ids and
            ('"' + name + '" => ' + wid + 'UL,') in reviewed
            for name, ver, wid, linked in addition_rows),
        "All 24 additional Workshop IDs and exact internal names")
require("ReviewedHudCopies.Resolve(" in compact and "ReviewedHudCopies.Resolve(" in read("Common/UI/TooltipCatalogPager.cs"),
        "Runtime owner and native tooltip use the same local identity resolver")
require("if (published != 0) return published;" in reviewed and not any(token in reviewed for token in ("Guid", "version", "ToLower", "DisplayName")) and
        not any(token in compact_policy for token in ("h.Version", "h.Token", "h.Hash", "h.Mvid", "hook.Version")) and
        not any(token in snapshot + roster_counts + grouping for token in ("CalamityVersion(", ".Version.ToString()")),
        "Published ID first, no third-party release or build fingerprints in local HUD and summon policy")
require(len(catalog_ids) == len(set(catalog_ids)) == 119 and
        set(["2567580488","2782337219","2906451681","2982372319","3044249615","3055383223","3449149200","3449158983"]).issubset(catalog_ids),
        "E.4-r1 approved catalog exact unique Workshop identities")
require("Unexpected E.4-r1 hardening cases: {passed}/31" in read("docs/native_hud_layout_tests.cs.txt") and
        "Unexpected capacity observation cases: {passed}/9" in read("docs/minion_policy_tests.cs.txt"),
        "E.4-r1 regression fixtures")
require(catalog_text.count("(3860534726|ProjectZenith)") == 1 and
        '3860534726UL => "ProjectZenith"' in read("Common/UI/TooltipCatalogPager.cs"),
        "PZ Workshop ID and exact local alias in catalog and rich captions")
require(catalog_text.count("(3863511478|StarsAboveCNUltra)") == 1 and
        '3863511478UL => "StarsAboveCNUltra"' in read("Common/UI/TooltipCatalogPager.cs") and
        'Unexpected CN Ultra cases: {passed}/5' in read("docs/native_hud_layout_tests.cs.txt"),
        "Stars Above CN Ultra catalog, rich captions and local identity tests")
require('buff.Mod.Name == "ProjectZenith" && BuffClassification.ZenithArmorStatus(identity)' in read("Common/Hud/BuffSnapshot.cs")
        and 'Unexpected Project Zenith cases: {passed}/6' in read("docs/native_hud_layout_tests.cs.txt"),
        "Scoped Zenith armor display classification and tests")
catalog_doc = read("docs/trusted_hud_catalog.md")
compat_doc = read("docs/compatibility.md")
require("119-entry" in catalog_doc and "119 unique Workshop IDs" in catalog_doc and
        all(token in catalog_doc for token in ("2567580488", "2782337219", "2906451681", "2982372319",
            "3044249615", "3055383223", "3449149200", "3449158983")),
        "E.4-r1 current catalog history and eight added Workshop IDs")
require("119 entries" in compat_doc and "All 119 entries" in compat_doc and
        "I've checked all ten of these Workshop items myself" in compat_doc and
        all(name in readme for name in ("Fargo's Enemy Modifiers", "Fargo's Music Mod",
            "Fargo's Soul Mod Extras", "Calamity - Fargo's Souls DLC", "the Thorium & More Add-ons translation patch",
            "瑟银&更多附属汉化补丁(繁体暂时停更)", "Spirit Classic", "Spirit Reforged", "Spirit Music Mod")),
        "E.4-r1 bilingual compatibility scope and README summary")
require("119 entries" in read("description.txt") and "119-entry list" in read("description_workshop.txt") and
        "119-entry HUD whitelist" in read("RELEASE_NOTES.md"),
        "E.4-r1 in-game and Workshop description count alignment")
require("only covers SBM's own Buff bar" in read("description_workshop.txt") and
        "只用于 SBM 自己的 Buff 栏" in read("description_workshop.txt"),
        "Workshop description limits the 119-entry list to SBM HUD integration")
# SBM's own presentation-only status Buff uses the existing native action path.
own_status = read("Common/Status/SummonManagerStatusSystem.cs")
own_buff = read("Common/Status/SummonManagerStatusBuff.cs")
own_policy = read("Common/Hud/OwnStatusPolicy.cs")
require("public bool ShowStatusBuff { get; set; } = true;" in hud_config and
        hud_config.index('[Header("StatusDisplay")]') < hud_config.index("public bool ShowStatusBuff") < hud_config.index("public bool ShowSourceMod"),
        "Default-on own status Buff in existing status section")
require(all(t in own_status for t in ("StatusBuffRegistry.RegisterNativeAction", "new StatusPlacement(true, OwnStatusPolicy.PreferredIndex)",
        "StatusBuffRegistry.Unregister", "ConfigManager.GeneratePopulatedClone(config)",
        "pending.Enabled = !config.Enabled;", "config.SaveChanges(pending, silent: true, broadcast: false)",
        "PostUpdateEverything()", "OwnStatusPolicy.LiveSlot", "p.DelBuff(own)", "p.AddBuff(buffType",
        "togglePending = false", "ResetWorld()", "Player.MaxBuffs", "Main.dedServ", "NetmodeID.Server")) and
        "PreferredIndex = 4" in own_policy and "free > 0 && due" in own_policy and
        all(t not in own_status for t in ("PauseNativeIntegration(", "RetryNativeIntegration(", "StopFrameProbe(", "LiveModConfig", "config.Enabled =")),
        "Own status lifetime and single native config transaction, no recovery bypass")
require(all(t in hud_preview for t in ("requested != StatusRetryScope", "autoRejected.Remove(requested)",
        "autoSuppressed || teardownFailed", "StatusGrouped", "StatusRecovering")) and
        "HudClickAction.Retry" in own_status and "HudClickAction.Ignore" in own_status and
        own_status.index("hud.RequestScopeCheck(requestedScope)") < own_status.index("ConfigManager.GeneratePopulatedClone(config)") and
        "liveFrame.Changed(" in compact and "NativeCompactPolicy.ValidateCommands(samples, DrawCounts()" in compact and
        "NativeBuffFrame.Expired(" in visibility and "NativeBuffFrame.Expired(" in compact and
        "buff-list-changed" in compact_policy and "compact.VerifyTransition(reason, visibility)" in frame,
        "Scoped user retry bypasses settings only, verified transitions keep hard stops")
require(all(t in own_buff for t in ("Main.buffNoSave[Type] = true", "Main.buffNoTimeDisplay[Type] = true",
        "RequestToggle(buffIndex)", "return false;", "ModifyBuffText")) and
        "PreDraw(" not in own_buff and "PostDraw(" not in own_buff,
        "Own status native drawing and right-click removal veto")
require((root / "Common/Status/SummonManagerStatusBuff.png").read_bytes() == (root / "icon_small.png").read_bytes(),
        "Own status Buff uses exact approved 30px icon")
require("Unexpected own status cases: {passed}/20" in read("docs/native_hud_layout_tests.cs.txt") and
        "OwnStatusPolicy.cs" in read("docs/test_native_hud_layout.py"), "Own status policy regression cases")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(t in loc for t in ("ShowStatusBuff:", "SummonManagerStatusBuff:", "HudGrouping:", "SaveFailed:",
        'Description: "[c/AAAAAA:', "StatisticsCapacity:", "StatisticsSlots:")) and
        all(t not in loc for t in ("HudEnabled:", "HudDisabled:", "SwitchToNative:", "SwitchToHud:")),
        f"{lang}: own status localization and gray native hint")
require(all(t in own_buff for t in ("BuffStatistics.TryLocalPlayer", "BuffStatistics.ActiveBuffSlots(player)",
        "Player.MaxBuffs", "player.slotsMinions", "player.maxMinions", "StatisticsUnavailable",
        '"[c/E3C989:"', '"F0A66E"', '"AAAAAA"', 'tip = hud + "\\n" + buffs + "\\n" + summons')) and
        all(t not in own_buff for t in ("GetRows(", "GetRowsV2(", "CurrentRemovalPreview(", "Mod.DisplayName", "OwnerLine(")),
        "Own status compact series summary, native counts and no self footer")
require('string.Equals(owner, "SummonBuffManager", StringComparison.Ordinal)' in read("Common/Hud/BuffHudPreviewState.cs"),
        "Own status source footer remains suppressed by existing policy")
# Status providers are independent from ordinary Buff group membership and mutations.
status_registry = read("Common/Hud/StatusBuffRegistry.cs")
status_policy = read("Common/Hud/StatusBuffPolicy.cs")
require(all(token in mod for token in ("GetStatusBuffApiVersion", "RegisterStatusBuffV1", "UnregisterStatusBuffV1", "IsStatusBuffPanelOpenV1", "PublishStatusBuffRowsV1", 'CleanupPolicy.Attempt(StatusBuffRegistry.ClearAll, Warn, "status registry");')), "Versioned data-only status Buff contract")
require(all(token in status_registry for token in ("ReferenceEquals(ModContent.GetModBuff(type)?.Mod, source)", "Flag(Main.buffNoSave, type)", "Flag(Main.buffNoTimeDisplay, type)", "Main.dedServ", "StatusBuffPolicy.TryCopy", "180UL", "StatusBuffPolicy.MaxProviders")) and "MaxProviders = 32, MaxRows = 256" in status_policy and "row.Length != 5" in status_policy and "ids.Add(row[0])" in status_policy and "char.IsControl(c)" in status_policy, "Owned registered status Buff, bounded copied plain rows and freshness")
require("StatusBuffRegistry.ClearWorld()" in hud_preview and "StatusBuffRegistry.Contains(id)" in snapshot and "entry.StatusBuff" in grouping and "ApplyStatusPlacement(result)" in grouping and "StatusBuffRegistry.TryPlacement(id" in snapshot and "MovementSpeedLimiter" not in grouping and "GroupKind.Status" in renderer and "GroupKind.Status" in group_icons and "source.SmallModIcon" in group_icons, "Separate pinned status cell and load/world lifecycle")
require("StatusBuffRegistry.SetOpen" in management and "StatusBuffPolicy.Filter" in management and "StatusBuffPolicy.RowHeight" in management and "StatusReadOnlyHint" in management and "StatusBuffRegistry.Contains(type)" in cancellation, "Shared committed management shell, read-only status rows, cancellation guard")
require("Unexpected status provider test count: {passed}/16" in read("docs/native_hud_layout_tests.cs.txt") and "StatusBuffPolicy.cs" in read("docs/test_native_hud_layout.py"), "Status data and native visibility regression cases")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(token in loc for token in ("StatusOpenHint:", "StatusReadOnlyHint:", "StatusNoData:", "StatusSearch:", "StatusNoResults:", "SmartFILO:", "SmartFIFO:")), f"{lang}: status and removal mode localization")
require("StatusPlacement.TryParse(args" in mod and "if (!useStatusPanel)" in status_registry and "PreferredIndex" in grouping and "StringComparer.Ordinal.Compare(left.StatusName" in grouping and "afterCollections = normal.Count" in grouping, "Generic status placement and owned opt-out")
require("SummonCountPolicy.DisplayLabel(raw)" in renderer and "DrawSummonCounter(" in render_state and "DrawSummonCounter(" in management and 'raw == "?/?"' in read("Common/Hud/SummonCountPolicy.cs") and "Unexpected status placement and count display test count: {passed}/17" in read("docs/native_hud_layout_tests.cs.txt"), "Presentation-only unknown count suppression and dash fallback")
require(all(token in roster_counts for token in ("IndexedRemaining", "UniqueSetRemaining", "BudgetMatches", "MergeClaim", "ambiguous-slot-claim", "projectile.minionSlots", "StaffMinionSlotsRequired", "ExoskeletonCannons", "KalandraMirrorBuff", "MagicHatBuff", "EndoCooperBuff", "CosmicViperEngineBuff")) and "Unexpected summon slot accounting cases: {passed}/38" in read("docs/native_hud_layout_tests.cs.txt"), "Actual occupied slots and bounded reviewed additional-unit rules")
# Additive native action capability; V1 version and false opt-out remain unchanged.
require(all(token in mod for token in ("GetStatusBuffNativeActionApiVersion", "RegisterStatusBuffNativeActionV1", "StatusBuffPolicy.TryParseNativeAction")) and "StatusInteraction.NativeAction" in status_registry and "UsesPanel(type)" in status_registry, "Optional native status action capability")
require('if (entry.StatusBuff) { Report("native-status-action"); return; }' in cancellation and "StatusBuffPolicy.MayRemove" in cancellation and "BuffRightClickAction.NativeAction" in compact and "status-mode-changed" in management, "Committed native action with unconditional status removal veto and panel isolation")
require("Unexpected native status action cases: {passed}/12" in read("docs/native_hud_layout_tests.cs.txt"), "Native action policy regression cases")
for lang in ("en-US", "zh-Hans"):
    require(all(token in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson") for token in ("StatusNativeActionHint:", "StatusNativeActionBody:")), f"{lang}: native action tooltip")
# Removal forecast is presentation-only, with independent controls and bounded cached planning.
removal_plan = read("Common/Minions/RemovalPreviewPlan.cs")
removal_ui = read("Common/Hud/RemovalPreviewPresentation.cs")
require("public RuleBadgeMode RuleBadges = RuleBadgeMode.Both;" in hud_config and "public RemovalBadgeMode RemovalBadges = RemovalBadgeMode.Both;" in hud_config and "[DefaultValue(RuleBadgeMode.Both)]" in hud_config and "[DefaultValue(RemovalBadgeMode.Both)]" in hud_config and all(f'JsonProperty("{name}",' in hud_config for name in ("ShowOuterRuleBadges", "ShowInnerRuleBadges", "ShowSummonRemovalBadges", "ShowGroupRemovalBadges")) and all(token in hud_config for token in ("HudGroupingPolicy.OuterRules(RuleBadges)", "HudGroupingPolicy.InnerRules(RuleBadges)", "HudGroupingPolicy.SummonRemoval(RemovalBadges)", "HudGroupingPolicy.GroupRemoval(RemovalBadges)")), "Independent rule and removal badge scope defaults and legacy migration")
require(all(token in system for token in ("destination: previewCandidates", "previewPlan.Select(previewCandidates", "CurrentRemovalPreview", "Stamp(player) != publishedStamp", "previewFailed = true", "if (fifoConflict)", "if (applying)", "RemovalPreviewPlan.RefreshTicks", "ClaimedBuff(victim.Type)")) and "RefreshTicks = 6" in removal_plan and "MinionPlanner.Select(ordered, deficit, mode)" in removal_plan, "Bounded read-only planner and freshness")
require(all(token not in removal_plan + removal_ui for token in (".Kill(", ".DelBuff(", "On_Player.", "RuleMark.Rejected", "RuleMark.Corrected")), "Removal presentation cannot mutate gameplay or rule semantics")
require("RuleBadge.DrawFrame" in removal_ui and "cell.Bottom - 14, 14, 14" in removal_ui and "opacity * 1.2f" in removal_ui and "ShowOuter" in compact and "ShowMember" in render_state and "ShowMember" in management and "RemovalPreviewPresentation.ListBadge" in hud_state, "Consistent passive pixel badge on all owned HUD surfaces")
require("RemovalPreviewPlan.cs" in read("docs/test_minion_policy.py") and "Unexpected removal preview test count: {passed}/32" in read("docs/minion_policy_tests.cs.txt") and "schema=III-B.4c-removal-v1" in hud_preview, "Removal dry-run cases and explicit diagnostic")
for lang in ("en-US", "zh-Hans"):
    loc = read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson")
    require(all(token in loc for token in ("RuleBadges:", "RemovalBadges:", "RuleBadgeMode:", "RemovalBadgeMode:", "RemovalPreviewHeading:", "RemovalPreviewBody:", "RemovalPreviewGroupBody:", "RemovalPreviewMode:", "RemovalPreviewFreed:", "RemovalPreviewReference:")), f"{lang}: removal badge localization")
require("ResolveDeficit(player.maxMinions, total, cost, out bool reference)" in system and "Math.Max(cost, deficit)" in removal_plan and "FullCapacity" in removal_plan and "snapshot is { FullCapacity: true } && (sentry ? config.ShowSentryGroupRemovalBadges : config.ShowGroupRemovalBadges)" in removal_ui
        and "ShowGroupPreview(config, snapshot)" in removal_ui and "ShowGroupPreview(config, sentry, sentry: true)" in removal_ui
        and "ShowGroupPreview(config, removal)" in render_state and "ShowGroupPreview(config, sentryRemoval, sentry: true)" in render_state
        and "!textOnly && config.ShowSummonRemovalBadges" not in render_state and "!textOnly && config.ShowSentryRemovalBadges" not in render_state,
        "Individual references preserved, compact, pixel and list groups require full capacity in their own pool")
# Forecast must sample the completed world tick, not the reset native slot counter.
preview_pre, preview_post = system.split("public override void PostUpdateEverything()", 1)
require("Apply(player, limit, staff: false)" in preview_pre.split("public override void PreUpdateProjectiles()", 1)[1] and "UpdateRemovalPreview(player)" not in preview_pre.split("public override void PreUpdateProjectiles()", 1)[1] and "try { UpdateRemovalPreview(player); }" in preview_post and "DescribeRemovalPreview(player)" in hud_preview and all(token in system for token in ("previewAttemptPreUsed", "previewAttemptPostUsed", "previewAttemptMeasured", "budget-mismatch", "no-deficit", "group-only-not-full", "insufficient-eligible-slots", "stamp-changed")), "Forecast uses completed native budget and explicit reason evidence")
# III-B.5a public adapters: machine values share the production roster, not label parsing.
public_api = read("Common/Hud/PublicSummonApi.cs")
api_policy = read("Common/Hud/PublicApiPolicy.cs")
require(all(token in mod for token in ("GetStatisticsApiVersion", "GetStatisticsRowsV1", "GetBuffStatisticsApiVersion", "GetBuffStatisticsRowsV1", "GetSummonApiVersion", "GetBuffCapacityV1", "GetSummonSlotUsageV1", "GetSummonCountV1", "GetSummonRosterV1", "GetRemovalPreviewV1", "GetHudApiVersion", "GetHudSurfaceIdsV1", "GetHudStateV1")) and 'args[0] is "GetBuffStatisticsRowsV1" or "GetStatisticsRowsV1"' in mod, "Versioned public domains and statistics aliases")
require(all(token in public_api for token in ("BuffStatistics.TryLocalPlayer", "BuffSnapshot.HasSummonEvidence(player,", "SummonRosterCounts.Read(player, buffId, counts)", "reading.OccupiedSlots, reading.AdditionalUnits", "new SortedSet<int>()", "Array.Empty<object[]>()", "CurrentRemovalPreview(player)?.CopyApi()")) and "EnsureScan();" in roster_counts and "private void EnsureScan()" in roster_counts and "double? OccupiedSlots" in roster_counts, "Native active owner, typed roster data, deduped bulk scan and cached forecast")
require(all(token not in public_api + api_policy for token in (".Kill(", ".AddBuff(", ".DelBuff(", "MinionPlanner.Select(", "UpdateRemovalPreview(", "reading.Label", ".Split(", "new Hook(")) and "new object[ids.Count][]" in removal_plan and "ids.Sort();" in removal_plan, "Read-only copied API results, no parsing or on-demand prediction")
require("PublicApiPolicy.RecentCommit(hasCommitted, lastCommittedTick, Main.GameUpdateCount)" in compact and "CompactCommitted && Eligible() && compact.RecentCommit" in frame and "PublicPanelVisible" in frame and "VisiblePanel(bool status)" in management and "PublicHudState" in hud_preview, "Public HUD state requires committed fresh native presentation")
require("PublicApiPolicy.cs" in read("docs/test_native_hud_layout.py") and "Unexpected public API schema cases: {passed}/15" in read("docs/native_hud_layout_tests.cs.txt") and "Unexpected removal preview API cases: {passed}/5" in read("docs/minion_policy_tests.cs.txt"), "Public API pure schema and isolated copy regression fixtures")
# III-B.5b: one statistics provider, local owned window and committed HUD state.
stats_window = read("Common/Hud/StatisticsWindowSystem.cs")
stats_state = read("Common/Hud/StatisticsWindowState.cs")
stats_layout = read("Common/Hud/StatisticsWindowLayout.cs")
stats_policy = read("Common/Hud/StatisticsWindowPolicy.cs")
require(all(token in stats for token in ("Buffs.Free", "Summons.Free", "Summons.Utilization", "Priority.Enabled", "Priority.Mode", "Priority.Staff", "Priority.Capacity", "Priority.Targets", "Priority.Prediction", "CurrentRemovalPreview(player)", "StatisticsWindowPolicy.FreeSlots")) and "BuffStatistics.GetRowsV2()" in stats_state and "GetBuffStatisticsRowsV1" in compat and "SummonRosterCounts" not in stats and "UpdateRemovalPreview" not in stats, "Single expanded read-only statistics source without roster polling or forced prediction")
require('KeybindLoader.RegisterKeybind(Mod, "ToggleBuffStatistics", Keys.None)' in stats_window and "Player.whoAmI != Main.myPlayer" in stats_window and "CanPresent()" in stats_window and "state.OwnsPointer" in stats_window and "PublicApiPolicy.RecentCommit" in stats_window and '"Statistics"' in public_api and "StatisticsWindowSystem>().PublicState" in public_api, "Local unbound statistics window and committed public HUD state")
require(all(token in stats_state for token in ("new StepButton", "new UIScrollbar()", "StatisticsWindowPolicy.Bounds", "StatisticsWindowPolicy.RefreshDue", "Main.LocalPlayer.mouseInterface = true", "PlayerInput.LockVanillaMouseScroll", "layout.Locked", "layout.Save(modOwner)")) and "Opacity = 75" in stats_layout and 'File.Move(temp, FilePath, true)' in stats_layout and "RefreshTicks = 6" in stats_policy and "HudTooltipText.Show" in read("Common/Hud/StatisticsRow.cs"), "Series statistics layout, bounded refresh, native scrollbar and localized row tooltip")
read_only_section = read("Common/Hud/ReadOnlySection.cs")
require("new ReadOnlySection(group)" in stats_state and "Height.Set(34, 0)" in read_only_section and "band.Left.Set(8, 0)" in read_only_section and 'new("", 1f)' in read("Common/Hud/StatisticsRow.cs"), "Shared read-only section and native-size typography")
# StatusTitle is the management-panel caption; native hover must use the
# provider-owned loader chain rather than the superseded synthetic title/body.
require("StatisticsWindowPolicy.FitText(item.Row.Value" in management and
        "fitWhole: true" in management and "Main.GetInputText(query)" in management and
        "StatisticsRows.Hex(item.Row.State" in management and
        "HudTooltipText.ShowWithHeadings" in management and
        'item.Row.Value + "]"' in management and
        "item.Row.Tooltip" in management and
        "BuffHudPreviewState.OwnerLine(group.Key.Owner)" in management and
        "BuffHudPreviewState.StatusTitle(group.Children[0].Type)" in management and
        "StatusBuffRegistry.TryNativeTooltip" in render_state and
        "StatusBuffPolicy.ComposeNativeTooltip(statusName, providerDescription)" in render_state and
        "BuffHudPreviewState.ShowMarked(body, mark, BuffHudPreviewState.OwnerLine(entry.Owner), problems)" in render_state,
        "Readable status values, complete hover and native search preservation")
require("StatisticsWindowPolicy.cs" in read("docs/test_native_hud_layout.py") and "Unexpected statistics window cases: {passed}/15" in read("docs/native_hud_layout_tests.cs.txt"), "Pure statistics layout and numeric regression cases")
require("!StatisticsWindowSystem.PointerOwned" in compact and "panel.Contains(mouse) && !StatisticsWindowSystem.PointerOwned" in management and "StatisticsWindowSystem.PointerOwned || !selected.HasValue" in management and "StatisticsWindowPolicy.FitText" in read("Common/Hud/StatisticsRow.cs"), "Owned overlap pointer isolation and fitted display with full tooltip")
# III-B.5c explicit runtime contract evidence, no periodic diagnostic scan.
statistics_diag = read("Common/Hud/StatisticsDiagnostics.cs")
require('KeybindLoader.RegisterKeybind(Mod, "PrintBuffStatistics", Keys.None)' in stats_window and "ToggleKey = PrintKey = null;" in stats_window and "if (!printPending && !auditPending) return;" in statistics_diag and "BuffStatistics.GetRowsV2()" in statistics_diag and "Mod.Call(" in statistics_diag and "schema=III-B.5c-v1" in statistics_diag and "public override void OnWorldUnload()" in statistics_diag and "RequestAudit()" in read("Common/Hud/BuffHudPreviewCommand.cs"), "Explicit local completed-tick statistics and API audit lifecycle")
require("Main.netMode == NetmodeID.Server" in stats and "player.whoAmI == Main.myPlayer" in stats and "player.buffTime[i] > 0" in public_api and "!budgetReliable && additional > 0" in api_policy and "Unexpected public contract cases: {passed}/12" in read("docs/native_hud_layout_tests.cs.txt"), "Local active identity and fail-closed numeric contract")
for lang in ("en-US", "zh-Hans"):
    require(all(token in read(f"Localization/Config/{lang}_Mods.SummonBuffManager.hjson") for token in ("PrintBuffStatistics.DisplayName:", "StatisticsAudit:", "StatisticsAuditFailed:")), f"{lang}: statistics diagnostics localization")
# Shared canonical localization lint (read-only, never rewrite translations).
for loc in sorted((root / "Localization").rglob("*.hjson")):
    for issue in localization_issues(loc.read_bytes()):
        require(False, f"{loc.relative_to(root)}: {issue}")

value_palette_raw = (root / "Common/UI/SeriesValueColor.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(value_palette_raw)).encode() + b"\0" + value_palette_raw).hexdigest() == "15711ae3236ea37cd24b91aebbc68494b785f4c8", "Shared provider value palette")
require("SeriesValueColor.ForOwner(StatusBuffRegistry.OwnerName(group.Key.Type), gold)" in read("Common/Hud/GroupManagementPanel.cs") and "rowColor, fit);" in read("Common/Hud/GroupManagementPanel.cs") and "registration.Source.Name" in read("Common/Hud/StatusBuffRegistry.cs"), "Status values use actual registered provider palette")

for lang, hover, chat in (("en-US", "1–4 entries per page", "(12 entries per page)"), ("zh-Hans", "每页显示 1–4 项", "（每页 12 项）")):
    loc = read("Localization/Config/" + lang + "_Mods.SummonBuffManager.hjson")
    require(hover in loc and chat in loc, lang + ": distinct adaptive hover and fixed chat paging")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.SummonBuffManager.hjson")
    require('General: "[i:509]' in loc and loc.count('Diagnostics: "[i:3123]') == 2, lang + ": shared icons")
for path in ("Common/Hud/BuffHudConfig.cs", "Common/Minions/MinionPriorityConfig.cs"):
    ordered_config = read(path)
    require(ordered_config.rfind('[Header("Diagnostics")]') == ordered_config.rfind("[Header("), "Final SBM diagnostics section " + path)

require("Dump(includeAccounting: false, armTooltip: false)" in hud_preview and "internal bool Dump() => Dump(includeAccounting: true);" in hud_preview, "Automatic preview snapshot separate from explicit trace")
require("TryNativeTooltip" in status_registry and "Main.GetBuffTooltip(player, type)" in status_registry and
        "BuffLoader.ModifyBuffText(type, ref name, ref description, ref rare)" in status_registry and
        status_registry.count("BuffLoader.ModifyBuffText(") == 1 and
        "name = nativeName;" in status_registry and "description = nativeDescription;" in status_registry and
        "return HasLiveStatusSlot(player, entry);" in status_registry and
        "player.buffType[slot] == type" in status_registry and
        all(token not in status_registry for token in ("TryReviewedTooltip", "SeriesTooltipContract", "GetRawConstantValue", "GetType().FullName", "System.Reflection", "MovementSpeedLimiter", "ProjectileEffectOpacity", "LiveModConfig", "EquipmentVanitySwitch")) and
        "StatusBuffRegistry.TryNativeTooltip" in render_state and "StatusBuffPolicy.ComposeNativeTooltip" in render_state and
        "return NativeGroupRenderState.ShowStatusTooltip" in hud_state and
        "StatusNativeActionBody" not in render_state and "StatusReadOnlyHint" not in render_state and
        "Unexpected native status tooltip composition cases: {passed}/8" in read("docs/native_hud_layout_tests.cs.txt"),
        "Generic native status hover: native loader chain, no identity gate, provider-owned content")
require(hud_config.index('[Header("Custom")]') < hud_config.index('[Header("StatusDisplay")]') < hud_config.index("public bool ShowSourceMod") < hud_config.index('[Header("Diagnostics")]'), "Status source setting after Custom and before Diagnostics")
require('[c/E3C989:{L("Greeting")}]' in read("Common/Hud/WelcomePlayer.cs"), "Collection-gold welcome greeting")
require("public bool ShowSourceMod { get; set; } = true;" in read("Common/Hud/BuffHudConfig.cs") and "ShowSourceMod" in read("Common/Hud/BuffHudPreviewState.cs"), "Optional external owner footer")
require("NativeCompactPolicy.CancellationSlot" in status_registry and "NativeGroupRenderState.ShowStatusTooltip" in hud_state and "ShowMarked(body, mark" in render_state, "Unique live status slot and safe preview routing with rule headings")
require("WelcomeDelayTicks = 30" in read("Common/Hud/WelcomePlayer.cs") and "PlayerDisconnect()" in read("Common/Hud/WelcomePlayer.cs") and "[c/AAAAAA:- v" in read("Common/Hud/WelcomePlayer.cs"), "Delayed multiline local welcome candidate")
require("NativeCompactPolicy.TryExtensionScope(mode, catalogPath, rejected == null)" in compact and
    "GlobalGate(namedTrust, trustedOwners, log, ref trustedSeen, ref otherSeen)" in compact and
    "trustedSeen |= catalog; otherSeen |= !catalog;" in compact and
    "compact.ObserveNativePre(slot, result, empty, geometry)" in frame and
    "passthrough |= compact?.PassthroughSlot == true;" in frame and
    "compact?.ObserveNativeLate(slot, currentType" in frame and
    "deferredNativeSlots.TryGetValue" in compact and "deferredNativeSlots.Remove(oldSlot)" in compact and
    "NativeCompactPolicy.SuspendCompactInput(NativeFirstEnabled, hover" in compact and
    "NativeCompactPolicy.RetryNativeTransition(NativeFirstEnabled, hover" in compact and
    "NativeCompactPolicy.NativeFirstVetoDuration(NativeFirstEnabled, nativeHiddenVeto)" in compact and
    "nativeIcon, nativeDuration" in frame and "sample.IconReservation.Valid" in shadow and
    "sample.DurationReservation.Valid" in shadow and
    "Unexpected A.2 native-first policy cases: {passed}/23" in read("docs/native_hud_layout_tests.cs.txt"), "A.2 native-first extension scope and pre-draw slot isolation with bounded late recovery")
require("TryReflow" in shadow and "ExperimentalOuterHook" in compact_policy and "catalogPath = trustedSeen && !otherSeen" in compact and "compact?.OwnershipEnabled != true" in frame and "PassthroughSlot" in compact and "NativeHudLayoutPlanner.Reservations" in compact and "OwnershipRetryDelay" in frame and "DrawConflictMarkers(samples)" in compact and "ShowHudConflictMarkers = true" in hud_config and "Unexpected ownership V2 cases: {passed}/20" in read("docs/native_hud_layout_tests.cs.txt"), "Scoped ownership and bounded geometry")
require('h.Method == "EditFunctionalInventory"' in compact_policy and
        "NamedSeriesEquipmentHook" in compact_policy and
        "method == outer && namedTrust" in compact and "trusted-series-outer" in compact and
        "Unexpected series equipment cases: {passed}/4" in read("docs/native_hud_layout_tests.cs.txt"),
        "Scoped EVS equipment outer coexistence; catalog enabled")
require("NativeHudLayoutPlanner.SummonFootprint(p.X, p.Y, equipmentMode)" in compact and
    "counter.FitsViewport(Main.screenWidth, Main.screenHeight)" in compact and
    "other.Intersects(footprint)" in compact and "occupied.Add(footprint)" in compact and
    "if (cell.Contains(mouse)) hovered = i;" in compact and
    "SummonFootprint(x, y, equipment)" in shadow and
    "Unexpected review counter footprint cases: {passed}/10" in read("docs/native_hud_layout_tests.cs.txt"), "Shared centered summon visual footprint without enlarged input")
tooltip_source = read("Common/Hud/HudTooltipText.cs")
require("try { return PresentBuffTooltip(player, entry, compact, interactive); }" in hud_state and
    'HudTooltipText.ReportFailure("buff", ex);' in hud_state and
    "try { PresentGroupTooltip(batch, group, config, anchor, hintKey, textOnly); }" in render_state and
    'HudTooltipText.ReportFailure("group", ex);' in render_state and
    'HudTooltipText.ReportFailure("status-native-callback", ex);' in status_registry and
    'HudTooltipText.ReportFailure("status-native-content", ex);' in status_registry and
    "FailureLogLimit = 8" in tooltip_source and "if (failureLogs >= FailureLogLimit) return;" in tooltip_source and
    'CleanupPolicy.Attempt(HudTooltipText.ResetFailures, CleanupWarning, "tooltip failures");' in hud_preview and
    "pendingCancellation = PresentHover" in compact and "NativeBuffCancellation.Request(target, equipmentMode, log)" in compact,
    "Local hover-only exception boundary, bounded diagnostics and unchanged native input dispatch")
require('"EquipmentVanitySwitch" => new Color(242, 154, 174)' in read("Common/UI/SeriesValueColor.cs"),
    "EVS registered provider accent")

# F.2 shared full statistics geometry and group presentation.
require("ReadOnlyStatisticsLayout.GroupRows" in stats_state and "ReadOnlyStatisticsLayout.Section" in stats_state and "Height.Set(64, 0)" in read("Common/Hud/StatisticsRow.cs"), "F.2 full read-only layout")

layout_raw = (root / "Common/UI/ReadOnlyStatisticsLayout.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(layout_raw)).encode() + b"\0" + layout_raw).hexdigest() == "9586acd2173d971f04027d0778a1c613cfc50ef6", "Shared full statistics layout source")

require("RegisterLmc" in mod and "lastCulture" in read("Common/UI/TooltipCatalogPager.cs"), "F.4 independent optional registrations and culture-aware catalog")

typed_raw = (root / "Common/UI/StatisticsRows.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(typed_raw)).encode() + b"\0" + typed_raw).hexdigest() == "ad5ac30f1b7da341b78a1c86550a9796f988ac37", "Shared V2 statistics source")
require(all(t in mod for t in ("GetStatisticsApiVersionV2", "GetStatisticsRowsV2", "GetStatusBuffRowsApiVersionV2", "PublishStatusBuffRowsV2")), "Additive statistics and status publication")
require("StatisticsRows.TryCopy" in status_policy and "GroupBy" in status_policy and "PublishV2" in status_registry, "Typed status data and grouped presentation")
require(hud_config.count("[CustomModConfigItem(typeof(IntegerPrecisionElement))]") == 3 and "[CustomModConfigItem(typeof(IntegerPrecisionElement))]" in read("Common/BuffCapacityConfig.cs"), "Four native integer precision settings")
require("NativeIntegerPrecision.Attach" in color_editor and "ChannelHeight = 66" in read("Common/Hud/NativeCustomEditorLayout.cs"), "Three RGB precision channels per palette")
require('"RegisterScalarEditor", this, typeof(IntegerPrecisionElement), typeof(int)' in mod, "Integer scalar compatibility")
for rel, digest in (("Common/UI/NativeIntegerPrecision.cs", "4d823604dc55adc60d6ba30d98954f41e90ebfd1"), ("Common/UI/IntegerPrecisionPolicy.cs", "d1b97fc832b3c71988073bd78a862f760766ff43"), ("Common/UI/NativePrecisionLabel.cs", "dbf18e2f02b432643682bf3c832f4f0651710c9b")):
    raw = (root / rel).read_bytes()
    require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == digest, "Shared native precision " + rel)
require("NativePrecisionLabel.Draw" in read("Common/UI/NativeIntegerPrecision.cs") and "NativePrecisionLabel.Draw" in color_editor, "Measured native precision labels")
require(len(re.findall(r"\bCheck\(", read("docs/integer_precision_tests.cs.txt"))) - 1 == 24 and (root / "docs/test_integer_precision.py").is_file(), "Authored shared integer policy fixtures")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    data = (root / name).read_bytes() if (root / name).is_file() else b""
    require(data[:8] == b"\x89PNG\r\n\x1a\n" and len(data) >= 24 and int.from_bytes(data[16:20], "big") == size and int.from_bytes(data[20:24], "big") == size, "Native placeholder or final asset dimensions " + name)
from native_section_contract import audit_native_sections
require(hashlib.sha1(b"blob " + str(len((root / "docs/native_section_contract.py").read_bytes())).encode() + b"\0" + (root / "docs/native_section_contract.py").read_bytes()).hexdigest() == "c807a7755b6409a3aeeffe2d6e2bdbddbf866d52", "Canonical native section contract")
errors.extend(audit_native_sections(root, "SummonBuffManager"))
# Icon v3 publication assets: exact original bytes, including sibling documentation copies.
for rel, expected_blob in {
    "docs/assets/movement_speed_limiter/icon.png": "fc3133c99785fbc09cc1e164ff7826844c9aff05",
    "docs/assets/movement_speed_limiter/icon/small.png": "87a215f8d0781dd99eef5dbc27250c72716d397b",
    "docs/assets/movement_speed_limiter/icon/workshop.png": "74176d7a3d01ede25ad8dfd7ad5a13b4d3868dbc",
    "docs/assets/live_mod_config/icon.png": "371a340efd5995f6f1715fc8d349f78df4699382",
    "docs/assets/live_mod_config/icon/small.png": "cb0f0dc2215988b149c98e4f996fcb32f44d4fc0",
    "docs/assets/live_mod_config/icon/workshop.png": "8573f86510be9bd3ca427550fc6fb708b7c23d8b",
    "docs/assets/opacity_transparency_controller/icon.png": "3613e2ae7b4fe15b61da60f0538aa2076c7bab26",
    "docs/assets/opacity_transparency_controller/icon/small.png": "da56d539b27cfe9b07a02875729d9b69dbe62650",
    "docs/assets/opacity_transparency_controller/icon/workshop.png": "819311cb3375849589a8f591b3c2461fc76f880c",
    "docs/assets/equipment_vanity_switch/icon.png": "1652bc577facbf2a39017af6490bd6a8979ad66d",
    "docs/assets/equipment_vanity_switch/icon/small.png": "a95762f29f3867a9940b36cbc308f3c64084a101",
    "docs/assets/equipment_vanity_switch/icon/workshop.png": "36a63fc9c56679ce92b8fcbabefb7c4e1722f8e9",
    "icon.png": "cf14505d16ddf9ed66485766dbd17ef5ea04219b",
    "icon_small.png": "821d0e38ab76febcc034245a780608a2c163059f",
    "icon_workshop.png": "39a2592c209df7d5f9bdde1b9cbdc59c4c1e6169",
}.items():
    asset = root / rel
    raw = asset.read_bytes() if asset.is_file() else b""
    size = 512 if rel.endswith(("icon_workshop.png", "/icon/workshop.png")) else 80 if rel.endswith("/icon.png") or rel == "icon.png" else 30
    require(raw[:8] == b"\x89PNG\r\n\x1a\n" and len(raw) >= 24 and
            int.from_bytes(raw[16:20], "big") == size and int.from_bytes(raw[20:24], "big") == size and
            hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == expected_blob,
            "Icon v3 exact asset " + rel)
    if rel.startswith("docs/assets/") and rel.endswith("/icon/small.png"):
        require(readme.count(rel) == 1, "Sibling icon reference " + rel)
require(not any((root / "docs").glob("assets_*")) and not (root / "docs/assests").exists(), "Canonical docs/assets paths")
from publication_contract import audit_publication
publication_raw = (root / "docs/publication_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(publication_raw)).encode() + b"\0" + publication_raw).hexdigest() == "424651be8849b4d791ae79d79eff9d94acad8989", "Canonical publication contract")
errors.extend(audit_publication(root, "SummonBuffManager"))
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Source checks passed" if args.source_only else "Static checks passed; compilation and runtime acceptance remain separate.")
