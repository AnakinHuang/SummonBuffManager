using System;

namespace SummonBuffManager.Common;

// A partially detached installation must not be treated as an ordinary
// unsupported hook; the owning HUD system must refuse further installs.
internal sealed class IncompleteCleanupException : InvalidOperationException
{
    internal IncompleteCleanupException(string message) : base(message) { }
}

// Teardown is best-effort: failure of one owned operation must not
// prevent the next independent cleanup. Normal gameplay is unaffected.
internal static class CleanupPolicy
{
    internal static bool Attempt(Action action, Action<string> warn, string stage)
    {
        try { action(); return true; }
        catch (Exception ex)
        {
            // Diagnostics must not interrupt the remaining cleanup either.
            try { warn(stage + ": " + ex.GetType().Name); }
            catch (Exception) { }
            return false;
        }
    }
}
