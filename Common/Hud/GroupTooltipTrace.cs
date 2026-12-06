using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace SummonBuffManager.Common.Hud;

// Explicit dump arms a bounded trace of the actual presentation route.
// World unload may occur on a different thread: swap a session reference
// instead of clearing the collection being used by the drawing thread.
internal static class GroupTooltipTrace
{
    private const int Maximum = 24;
    private sealed class Session
    {
        internal readonly int Id;
        internal readonly Action<string> Log;
        internal readonly Stopwatch Timer = Stopwatch.StartNew();
        internal readonly HashSet<(string Path, GroupKey Key, RuleMark Mark, RuleProblem Problems, int Count, int Shown)> Seen = new();
        internal Session(int id, Action<string> log) { Id = id; Log = log; }
    }

    private static Session current;

    internal static void Arm(int id, Action<string> write)
    {
        var state = new Session(id, write);
        Interlocked.Exchange(ref current, state);
        write($"[SBM][HUD][TOOLTIP] schema=III-B.2c-1-r6 session={id} armed=45s limit={Maximum} modMVID={typeof(GroupTooltipTrace).Module.ModuleVersionId}");
    }

    internal static void Observe(BuffGroup group, string path, string captionHex,
        (string Text, string Hex)[] parts, int shown)
    {
        var state = Volatile.Read(ref current);
        if (state == null) return;
        if (state.Timer.Elapsed.TotalSeconds >= 45 || state.Seen.Count >= Maximum)
        {
            Interlocked.CompareExchange(ref current, null, state);
            return;
        }
        var key = (path, group.Key, group.Mark, group.Problems, group.Children.Length, shown);
        if (!state.Seen.Add(key)) return;
        string segments = string.Join("|", parts.Select(p => p.Hex + ":" + p.Text));
        string members = string.Join(",", group.Children.Take(256).Select(e =>
            $"{e.Type}:{e.Mark}:{e.Problems}"));
        if (ReferenceEquals(Volatile.Read(ref current), state))
            state.Log($"[SBM][HUD][TOOLTIP] session={state.Id} path={path} group={group.Key.Kind} owner={group.Key.Owner} type={group.Key.Type} mark={group.Mark} problems={group.Problems} captionBase={captionHex} shown={shown}/{group.Children.Length} segments={segments} members={members}");
    }

    internal static void Clear() => Interlocked.Exchange(ref current, null);
}
