using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace SummonBuffManager.Common;

// Experimental 1.4.4 loader-only detour. The native resize routine runs first;
// the selected count is replaced before returning to the remaining loader steps.
// Never install this for the normal mode; never mutate capacity in a world.
internal sealed class ExactCapacityHook : IDisposable
{
    private delegate void ResizeOrig();
    private delegate void ResizeDetour(ResizeOrig orig);

    private readonly FieldInfo extraCount;
    private readonly int requestedExtra;
    private Hook hook;
    private bool disposed;
    internal bool Applied { get; private set; }

    internal ExactCapacityHook(int total)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
        var method = typeof(BuffLoader).GetMethod("ResizeArrays", flags, null, Type.EmptyTypes, null);
        extraCount = typeof(BuffLoader).GetField("extraPlayerBuffCount", flags);
        if (method == null || method.ReturnType != typeof(void) || extraCount == null ||
            extraCount.FieldType != typeof(int) || extraCount.IsInitOnly || extraCount.IsLiteral)
            throw new InvalidOperationException("[SBM] Experimental exact capacity is unavailable for this tModLoader build. Disable ExactCapacity and reload.");

        requestedExtra = (int)CapacityPolicy.Extra(total);
        hook = new Hook(method, (ResizeDetour)Resize);
    }

    private void Resize(ResizeOrig orig)
    {
        orig();
        if (disposed) return;
        extraCount.SetValue(null, requestedExtra);
        Applied = true;
    }

    public void Dispose()
    {
        disposed = true;
        Applied = false;
        var owned = hook;
        hook = null;
        owned?.Dispose();
    }
}
