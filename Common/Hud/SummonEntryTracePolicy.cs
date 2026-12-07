namespace SummonBuffManager.Common.Hud;

// Diagnostic bounds only; observations never grant classification or authority.
internal static class SummonEntryTracePolicy
{
    internal const int RowLimit = 4096;
    internal const int SampleLimit = 7200;
    internal static bool ValidDuration(int seconds) => seconds is 45 or 60;
    internal static bool Expired(long elapsed, int seconds, int samples) =>
        elapsed >= seconds * 1000L || samples >= SampleLimit;
    internal static bool CanRecord(int rows) => rows < RowLimit;
}
