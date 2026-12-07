using System;

namespace SummonBuffManager.Common.Hud;

// Pure bounded per-path CPU/managed-allocation series. Measurements are
// individual successful production calls, not whole-frame timings.
internal sealed class HudRuntimeProfileSeries
{
    internal const int Limit = 8192;
    private readonly long[] ticks, bytes;
    internal int Count { get; private set; }
    internal long Dropped { get; private set; }
    internal HudRuntimeProfileSeries(int capacity = Limit)
    {
        if (capacity < 1 || capacity > Limit) throw new ArgumentOutOfRangeException(nameof(capacity));
        ticks = new long[capacity];
        bytes = new long[capacity];
    }
    internal bool CanSample()
    {
        if (Count < ticks.Length) return true;
        Dropped++;
        return false;
    }
    internal void Add(long elapsed, long allocated)
    {
        if (Count >= ticks.Length || elapsed < 0 || allocated < 0) return;
        ticks[Count] = elapsed;
        bytes[Count++] = allocated;
    }
    internal readonly record struct Summary(int Count, long Dropped, long MinTicks, long P50Ticks,
        long P95Ticks, long MaxTicks, long MinBytes, long P50Bytes, long P95Bytes, long MaxBytes);
    internal Summary Finish()
    {
        if (Count == 0) return new(0, Dropped, 0, 0, 0, 0, 0, 0, 0, 0);
        Array.Sort(ticks, 0, Count);
        Array.Sort(bytes, 0, Count);
        int p50 = (int)Math.Ceiling(Count * .50) - 1, p95 = (int)Math.Ceiling(Count * .95) - 1;
        return new(Count, Dropped, ticks[0], ticks[p50], ticks[p95], ticks[Count - 1],
            bytes[0], bytes[p50], bytes[p95], bytes[Count - 1]);
    }
}

internal static class HudRuntimeProfilePolicy
{
    internal enum CommandAction { Invalid, Start, Status, Stop }

    // Tokens include the profile subcommand. No permissive fallback to an
    // unrelated HUD command, and no culture-dependent number parsing.
    internal static CommandAction ParseCommand(string[] args, out int seconds)
    {
        seconds = 60;
        if (args == null || args.Length == 0 ||
            !string.Equals(args[0], "profile", StringComparison.OrdinalIgnoreCase))
            return CommandAction.Invalid;
        if (args.Length == 1) return CommandAction.Start;
        if (args.Length == 2)
        {
            if (string.Equals(args[1], "status", StringComparison.OrdinalIgnoreCase)) return CommandAction.Status;
            if (string.Equals(args[1], "stop", StringComparison.OrdinalIgnoreCase)) return CommandAction.Stop;
            if (string.Equals(args[1], "start", StringComparison.OrdinalIgnoreCase)) return CommandAction.Start;
        }
        string duration = args.Length == 2 ? args[1] :
            args.Length == 3 && string.Equals(args[1], "start", StringComparison.OrdinalIgnoreCase) ? args[2] : null;
        if (duration == "45") { seconds = 45; return CommandAction.Start; }
        if (duration == "60") return CommandAction.Start;
        return CommandAction.Invalid;
    }

    internal static bool ValidDuration(int seconds) => seconds is 45 or 60;
    internal static bool Expired(long start, long now, int seconds) => now - start >= seconds * 1000L;
}
