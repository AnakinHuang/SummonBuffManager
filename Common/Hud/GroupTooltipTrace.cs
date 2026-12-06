using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SummonBuffManager.Common.Hud;

// Explicit dump arms a bounded trace of the actual presentation route.
// No per-frame strings, logs or state retention when inactive.
internal static class GroupTooltipTrace
{
    private const int Maximum = 24;
    private static readonly HashSet<(string Path, GroupKey Key, RuleMark Mark, RuleProblem Problems, int Count, int Shown)> seen = new();
    private static Stopwatch timer;
    private static Action<string> log;
    private static int session;

    internal static void Arm(int id, Action<string> write)
    {
        Clear();
        session = id;
        log = write;
        timer = Stopwatch.StartNew();
        log($"[SBM][HUD][TOOLTIP] schema=III-B.2c-1-r6 session={session} armed=45s limit={Maximum} modMVID={typeof(GroupTooltipTrace).Module.ModuleVersionId}");
    }

    internal static void Observe(BuffGroup group, string path, string captionHex,
        (string Text, string Hex)[] parts, int shown)
    {
        if (log == null) return;
        if (timer.Elapsed.TotalSeconds >= 45 || seen.Count >= Maximum)
        {
            Clear();
            return;
        }
        var key = (path, group.Key, group.Mark, group.Problems, group.Children.Length, shown);
        if (!seen.Add(key)) return;
        string segments = string.Join("|", parts.Select(p => p.Hex + ":" + p.Text));
        string members = string.Join(",", group.Children.Select(e =>
            $"{e.Type}:{e.Mark}:{e.Problems}"));
        log($"[SBM][HUD][TOOLTIP] session={session} path={path} group={group.Key.Kind} owner={group.Key.Owner} type={group.Key.Type} mark={group.Mark} problems={group.Problems} captionBase={captionHex} shown={shown}/{group.Children.Length} segments={segments} members={members}");
    }

    internal static void Clear()
    {
        log = null;
        timer = null;
        seen.Clear();
    }
}
