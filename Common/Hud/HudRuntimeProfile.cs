using System;
using System.Diagnostics;

namespace SummonBuffManager.Common.Hud;

// Opt-in main-thread sampling at existing production call sites. No new
// native hooks, per-frame logs, timers, cross-frame gameplay state or callbacks.
internal sealed class HudRuntimeProfile
{
    internal enum Path { Snapshot, RosterMember }
    private static HudRuntimeProfile current;
    private readonly long start = Environment.TickCount64;
    private readonly int thread = Environment.CurrentManagedThreadId;
    private readonly int seconds;
    private readonly HudRuntimeProfileSeries snapshot = new(), rosterMember = new();
    private HudRuntimeProfile(int seconds) => this.seconds = seconds;
    internal static bool Active => current != null;
    internal static bool Expired => current != null &&
        HudRuntimeProfilePolicy.Expired(current.start, Environment.TickCount64, current.seconds);
    internal static string Status => current == null ? "idle" : "active-" + current.seconds + "s";

    internal static bool Start(int seconds)
    {
        if (current != null || !HudRuntimeProfilePolicy.ValidDuration(seconds)) return false;
        current = new(seconds);
        return true;
    }
    internal static Sample Begin(Path path)
    {
        var profile = current;
        if (profile == null || profile.thread != Environment.CurrentManagedThreadId ||
            HudRuntimeProfilePolicy.Expired(profile.start, Environment.TickCount64, profile.seconds))
            return default;
        var series = path == Path.Snapshot ? profile.snapshot : profile.rosterMember;
        if (!series.CanSample()) return default;
        return new(profile, series, Stopwatch.GetTimestamp(), GC.GetAllocatedBytesForCurrentThread());
    }
    internal readonly struct Sample
    {
        private readonly HudRuntimeProfile profileSession;
        private readonly HudRuntimeProfileSeries series;
        private readonly long ticks, bytes;
        internal Sample(HudRuntimeProfile profileSession, HudRuntimeProfileSeries series, long ticks, long bytes)
        {
            this.profileSession = profileSession;
            this.series = series;
            this.ticks = ticks;
            this.bytes = bytes;
        }
        internal void Complete()
        {
            if (profileSession == null || !ReferenceEquals(profileSession, current)) return;
            long elapsed = Stopwatch.GetTimestamp() - ticks;
            long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
            series.Add(elapsed, allocated);
        }
    }
    internal static void Stop(string reason, Action<string> log)
    {
        var profile = current;
        if (profile == null) return;
        current = null;
        long elapsed = Environment.TickCount64 - profile.start;
        log(FormattableString.Invariant($"schema=III-B.4b-1 mode=production-calls reason={reason} seconds={profile.seconds} elapsedMs={elapsed} frequency={Stopwatch.Frequency} modMVID={typeof(HudRuntimeProfile).Module.ModuleVersionId}"));
        Report("snapshot", profile.snapshot.Finish(), log);
        Report("roster-member", profile.rosterMember.Finish(), log);
        log("result=complete state=idle");
    }
    private static void Report(string path, HudRuntimeProfileSeries.Summary s, Action<string> log)
    {
        log(FormattableString.Invariant($"path={path} samples={s.Count} dropped={s.Dropped} minTicks={s.MinTicks} p50Ticks={s.P50Ticks} p95Ticks={s.P95Ticks} maxTicks={s.MaxTicks} minBytes={s.MinBytes} p50Bytes={s.P50Bytes} p95Bytes={s.P95Bytes} maxBytes={s.MaxBytes}"));
    }
}
