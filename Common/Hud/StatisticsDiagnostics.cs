using AnakinsQoL.Internal;
using System;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Explicit local requests; no automatic polling or gameplay writes.
internal sealed class StatisticsDiagnostics : ModSystem
{
    private bool printPending, auditPending;
    internal void RequestPrint() => printPending = true;
    internal void RequestAudit() => auditPending = true;

    public override void PostUpdateEverything()
    {
        if (!printPending && !auditPending) return;
        bool print = printPending, audit = auditPending;
        printPending = auditPending = false;
        if (!BuffStatistics.TryLocalPlayer(out _)) return;
        if (print)
        {
            try { Print(); }
            catch (Exception ex) { Mod.Logger.Warn("[SBM][STATISTICS] request failed: " + ex.GetType().Name); }
        }
        if (audit)
        {
            try { Audit(); }
            catch (Exception ex)
            {
                Mod.Logger.Warn("[SBM][API] request failed: " + ex.GetType().Name);
                Main.NewText("[SBM] " + BuffStatistics.L("StatisticsAuditFailed"), Color.OrangeRed);
            }
        }
    }

    private void Print()
    {
        var rows = BuffStatistics.GetRowsV2();
        if (!StatisticsRows.TryCopy(rows, 128, out _) || rows.Length == 0) return;
        var text = new StringBuilder("[SBM]\n").Append(BuffStatistics.L("StatisticsTitle"));
        Main.NewText("[SBM]", SummonBuffManager.Accent);
        Main.NewText(BuffStatistics.L("StatisticsTitle"), SummonBuffManager.Accent);
        string section = null;
        foreach (var row in rows)
        {
            if (section != row[1])
            {
                section = row[1];
                Main.NewText(section, SummonBuffManager.Accent);
                text.Append('\n').Append(section);
            }
            string line = row[2] + ": " + row[3];
            Main.NewText(row[2] + ": [c/" + StatisticsRows.Hex(row, "FFFFFF") + ":" + row[3] + "]", Color.White);
            text.Append('\n').Append(line);
        }
        Mod.Logger.Info("[SBM][STATISTICS] schema=III-B.5c-v1 mvid=" +
            typeof(StatisticsDiagnostics).Module.ModuleVersionId + " rows=" + rows.Length + "\n" + text);
    }

    private void Audit()
    {
        int passed = 0, total = 0;
        void Check(string id, bool ok)
        {
            total++;
            if (ok) passed++;
            Mod.Logger.Info("[SBM][API] case=" + id + " result=" + (ok ? "PASS" : "FAIL"));
        }
        Mod.Logger.Info("[SBM][API] schema=III-B.5c-v1 begin mvid=" + typeof(StatisticsDiagnostics).Module.ModuleVersionId +
            " tick=" + Main.GameUpdateCount);
        Check("versions", new[] { "GetStatisticsApiVersion", "GetBuffStatisticsApiVersion", "GetSummonApiVersion",
            "GetHudApiVersion", "GetStatusBuffApiVersion" }.All(id => Mod.Call(id) is int version && version == 1));
        Check("invalid-arguments", Mod.Call("UnknownSbmApi") == null && Mod.Call("GetSummonCountV1", -1) == null &&
            Mod.Call("GetSummonCountV1", "1") == null && Mod.Call("GetHudStateV1", "Unknown") == null &&
            Mod.Call("GetStatisticsRowsV1", 1) == null && Mod.Call(Array.Empty<object>()) == null);
        var rows = Mod.Call("GetStatisticsRowsV1") as string[][];
        var legacy = Mod.Call("GetBuffStatisticsRowsV1") as string[][];
        Check("statistics-alias", PublicApiPolicy.ValidRows(rows) && PublicApiPolicy.ValidRows(legacy) &&
            rows.Length == 15 && rows.Length == legacy.Length && rows.Zip(legacy, (a,b) => a.SequenceEqual(b)).All(x => x));
        var typed = Mod.Call("GetStatisticsRowsV2") as string[][];
        Check("statistics-v2-version", Mod.Call("GetStatisticsApiVersionV2") is int v2 && v2 == 2 && Mod.Call("GetStatusBuffRowsApiVersionV2") is int statusV2 && statusV2 == 2);
        Check("statistics-v2-projection", StatisticsRows.TryCopy(typed, 128, out _) && typed.Length == 15 && rows != null && rows.Length == typed.Length && rows.Zip(typed, (a,b) => a.SequenceEqual(b.Take(5))).All(x => x));
        Check("statistics-copy", rows != null && legacy != null && !ReferenceEquals(rows, legacy) &&
            rows.Zip(legacy, (a,b) => !ReferenceEquals(a,b)).All(x => x));
        var capacity = Mod.Call("GetBuffCapacityV1") as object[];
        Check("buff-capacity", capacity is { Length: 5 } && capacity[0] is int requested && requested > 0 &&
            capacity[1] is int actual && actual == Player.MaxBuffs && capacity[2] is int used && used >= 0 &&
            capacity[3] is int free && free == Math.Max(0, actual-used) && capacity[4] is bool);
        var slots = Mod.Call("GetSummonSlotUsageV1") as object[];
        Check("summon-slots", slots is { Length: 4 } && slots[0] is double occupied && double.IsFinite(occupied) &&
            occupied >= 0 && slots[1] is int max && max >= 0 && slots[2] is double remaining &&
            remaining == Math.Max(0, max-occupied) && slots[3] is int count && count >= 0);
        var roster = Mod.Call("GetSummonRosterV1") as object[][];
        bool validRoster = roster != null && roster.All(PublicApiPolicy.ValidCountRow) &&
            roster.Select(a => (int)a[0]).SequenceEqual(roster.Select(a => (int)a[0]).Distinct().OrderBy(id => id));
        Check("roster-schema", validRoster);
        if (validRoster && roster.Length > 0)
        {
            var single = Mod.Call("GetSummonCountV1", (int)roster[0][0]) as object[];
            Check("single-bulk", single != null && single.SequenceEqual(roster[0]) && !ReferenceEquals(single, roster[0]));
            foreach (var row in roster)
                Mod.Logger.Info(FormattableString.Invariant($"[SBM][API] roster buff={row[0]} occupied={row[1] ?? "null"} additional={row[2] ?? "null"} quality={row[3]} budget={row[4]}"));
        }
        else Mod.Logger.Info("[SBM][API] coverage=single-bulk skipped (empty or invalid roster)");
        var surfaces = Mod.Call("GetHudSurfaceIdsV1") as string[];
        Check("hud-surfaces", surfaces != null && surfaces.SequenceEqual(new[] { "BuffHud", "GroupManagement", "StatusPanel", "Statistics" }));
        bool statesValid = surfaces != null;
        if (surfaces != null)
            foreach (string surface in surfaces)
            {
                var state = Mod.Call("GetHudStateV1", surface) as string;
                statesValid &= state is "Unavailable" or "Disabled" or "Hidden" or "Suspended" or "Visible";
                Mod.Logger.Info("[SBM][API] surface=" + surface + " state=" + state);
            }
        Check("hud-states", statesValid);
        var prediction = Mod.Call("GetRemovalPreviewV1");
        if (prediction != null)
        {
            var copy = Mod.Call("GetRemovalPreviewV1") as object[];
            bool valid = prediction is object[] a && a.Length == 8 && copy is { Length: 8 } &&
                !ReferenceEquals(a, copy) && a[7] is object[][] targets && copy[7] is object[][] other &&
                targets.Length == other.Length && !ReferenceEquals(targets, other) &&
                targets.Zip(other, (x,y) => !ReferenceEquals(x,y) && x.SequenceEqual(y)).All(x => x) &&
                a.Take(7).SequenceEqual(copy.Take(7));
            Check("preview-copy", valid);
        }
        else Mod.Logger.Info("[SBM][API] coverage=preview-copy skipped (no published plan)");
        string summary = passed + "/" + total;
        Mod.Logger.Info("[SBM][API] end=" + summary + " roster=" + (roster?.Length ?? -1) +
            " preview=" + (prediction == null ? "unavailable" : "ready"));
        Main.NewText("[SBM] " + BuffStatistics.L("StatisticsAudit") + ": " + summary,
            passed == total ? SummonBuffManager.Accent : Color.OrangeRed);
    }

    public override void OnWorldLoad() => printPending = auditPending = false;
    public override void OnWorldUnload() => printPending = auditPending = false;
    public override void Unload() => printPending = auditPending = false;
}
