using System;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI.Gamepad;

namespace SummonBuffManager.Common.Hud;

// The equipment page draws every visible buff, even beyond the last
// registered controller link. Preserve every icon and every valid link.
public sealed class EquipmentNavigation : ModSystem
{
    private static bool reported;
    public override void Load()
    {
        if (!Main.dedServ) IL_Main.DrawInventory += PatchBuffLink;
    }
    public override void Unload()
    {
        if (!Main.dedServ) IL_Main.DrawInventory -= PatchBuffLink;
        reported = false;
    }

    internal static void PatchBuffLink(ILContext il)
    {
        // Limit the edit to DrawBuffIcon -> 9000 + visibleIndex -> SetPosition.
        // Nothing else in the inventory, including accessories, shares the shim.
        Instruction site = null;
        int lastIcon = -100, linkBase = -100;
        for (int i = 0; i < il.Instrs.Count; i++)
        {
            var ins = il.Instrs[i];
            if (ins.Operand is MethodReference draw && draw.DeclaringType.FullName == "Terraria.Main" && draw.Name == "DrawBuffIcon")
                lastIcon = i;
            if (ins.MatchLdcI4(9000) && i - lastIcon <= 16 && ins.Next?.Next?.OpCode == OpCodes.Add)
                linkBase = i;
            if (i - linkBase > 24 || linkBase <= lastIcon || ins.OpCode != OpCodes.Call ||
                ins.Operand is not MethodReference m || m.DeclaringType.FullName != typeof(UILinkPointNavigator).FullName ||
                m.Name != "SetPosition" || m.Parameters.Count != 2 ||
                m.Parameters[0].ParameterType.FullName != "System.Int32" ||
                m.Parameters[1].ParameterType.FullName != typeof(Vector2).FullName) continue;
            if (site != null) { site = null; break; }
            site = ins;
        }
        if (site == null)
        {
            ModContent.GetInstance<EquipmentNavigation>()?.Mod.Logger.Warn("[SBM] Equipment buff navigation site not unique. Kept native navigation.");
            return;
        }
        var cursor = new ILCursor(il);
        cursor.Goto(site);
        cursor.Remove();
        cursor.EmitDelegate<Action<int, Vector2>>(Position);
    }

    internal static void Position(int id, Vector2 point)
    {
        if (UILinkPointNavigator.Points.ContainsKey(id))
        {
            UILinkPointNavigator.SetPosition(id, point);
            return;
        }
        if (reported) return;
        reported = true;
        ModContent.GetInstance<EquipmentNavigation>()?.Mod.Logger.Info($"[SBM] Equipment link {id} unavailable. Preserved native buff drawing.");
    }
}
