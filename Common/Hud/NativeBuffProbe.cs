using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;

namespace SummonBuffManager.Common.Hud;

// Optional, temporary observation only. Never installed during ordinary
// play; forward every call to the existing native/third-party hook chain.
internal sealed class NativeBuffProbe : IDisposable
{
    private delegate int DrawOrig(int drawBuffText, int slot, int x, int y);
    private delegate int DrawDetour(DrawOrig orig, int drawBuffText, int slot, int x, int y);
    private readonly List<string> regular = new(), equipment = new();
    private readonly Stopwatch timer = Stopwatch.StartNew();
    private readonly Action<string> log;
    private Hook hook;
    private bool regularDone, equipmentDone;
    private readonly HashSet<int> inventoryPages = new();
    private bool? lastInventory;
    private int lastPage = -1, contextRecords, inventoryCalls, equipmentCalls;
    internal string Status => $"regular={regularDone} equipment={equipmentDone} inventoryCalls={inventoryCalls} equipmentCalls={equipmentCalls}";
    internal bool Finished => (regularDone && equipmentDone) || timer.Elapsed.TotalSeconds >= 45;

    internal NativeBuffProbe(Action<string> log)
    {
        this.log = log;
        var method = typeof(Main).GetMethod("DrawBuffIcon",
            BindingFlags.Public | BindingFlags.Static, null,
            new[] { typeof(int), typeof(int), typeof(int), typeof(int) }, null);
        if (method == null || method.ReturnType != typeof(int))
            throw new InvalidOperationException("Native DrawBuffIcon signature unavailable");
        hook = new Hook(method, (DrawDetour)Observe);
    }

    private int Observe(DrawOrig orig, int drawBuffText, int slot, int x, int y)
    {
        // Original invocation is not in a catch block: preserve native errors.
        List<string> target = null;
        int buff = 0;
        try
        {
            if (!Main.gameMenu && !Main.ingameOptionsWindow)
            {
                if (Main.playerInventory)
                {
                    inventoryCalls++;
                    if (Main.EquipPage == 2) equipmentCalls++;
                }
                if (!Main.playerInventory && !regularDone)
                    target = regular;
                else if (Main.playerInventory && Main.EquipPage == 2 && !equipmentDone)
                    target = equipment;
                if (target != null && slot >= 0 && slot < Main.LocalPlayer.buffType.Length)
                    buff = Main.LocalPlayer.buffType[slot];
            }
        }
        catch (Exception)
        {
            target = null;
        }
        int result = orig(drawBuffText, slot, x, y);
        // Diagnostics cannot affect the return value or native input path.
        if (target != null && target.Count < 256)
        {
            try { target.Add($"{slot}:{buff}@{x},{y}({drawBuffText}->{result})"); }
            catch (Exception) { }
        }
        return result;
    }

    // Called from UpdateUI, outside the native draw call, so a sample captures
    // one draw interval and logging/disposal never occur inside the detour.
    internal void Flush()
    {
        if (contextRecords < 16 && (lastInventory != Main.playerInventory || lastPage != Main.EquipPage))
        {
            lastInventory = Main.playerInventory;
            lastPage = Main.EquipPage;
            contextRecords++;
            log($"[SBM][HUD][PROBE] context inventory={Main.playerInventory} equipPage={Main.EquipPage}");
        }
        if (Main.playerInventory && inventoryPages.Count < 16 && inventoryPages.Add(Main.EquipPage))
            log($"[SBM][HUD][PROBE] inventoryPage={Main.EquipPage}");
        if (!regularDone && regular.Count > 0)
        {
            regularDone = true;
            log("[SBM][HUD][PROBE] regular: " + string.Join(" ", regular));
            regular.Clear();
        }
        if (!equipmentDone && equipment.Count > 0)
        {
            equipmentDone = true;
            log("[SBM][HUD][PROBE] equipment: " + string.Join(" ", equipment));
            equipment.Clear();
        }
    }

    public void Dispose()
    {
        hook?.Dispose();
        hook = null;
    }
}
