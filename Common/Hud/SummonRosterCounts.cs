using System;
using Terraria;
using Terraria.ID;

namespace SummonBuffManager.Common.Hud;

// Read-only current player counts. Simple vanilla identities cross-checked
// against SummonersAssociation 1.4; complex/unknown types are not guessed.
// Numerator for unverified declared mod link is an observed projectile count,
// explicitly marked approximate; denominator is unknown, never a fabricated cap.
internal static class SummonRosterCounts
{
    private static int SimpleVanilla(int buff) => buff switch
    {
        BuffID.BabyBird => ProjectileID.BabyBird,
        BuffID.BabySlime => ProjectileID.BabySlime,
        BuffID.FlinxMinion => ProjectileID.FlinxMinion,
        BuffID.VampireFrog => ProjectileID.VampireFrog,
        BuffID.HornetMinion => ProjectileID.Hornet,
        BuffID.ImpMinion => ProjectileID.FlyingImp,
        BuffID.BatOfLight => ProjectileID.BatOfLight,
        BuffID.Smolstar => ProjectileID.Smolstar,
        BuffID.UFOMinion => ProjectileID.UFOMinion,
        BuffID.Ravens => ProjectileID.Raven,
        BuffID.SharknadoMinion => ProjectileID.Tempest,
        BuffID.DeadlySphere => ProjectileID.DeadlySphere,
        BuffID.StardustMinion => ProjectileID.StardustCellMinion,
        BuffID.EmpressBlade => ProjectileID.EmpressBlade,
        _ => 0
    };

    internal static string Label(Player player, int buff)
    {
        int type = SimpleVanilla(buff);
        bool verified = type > 0;
        if (!verified && buff >= BuffID.Count && !BuffSnapshot.TryUniqueSummonLink(buff, out type))
            return "?/?";
        if (type <= 0 || type >= player.ownedProjectileCounts.Length) return "?/?";
        int count = player.ownedProjectileCounts[type];
        // Native simple count is exact for the reviewed primary projectile;
        // no separate type-specific maximum is exposed. Show shared budget
        // only in the aggregate header/counter, not as a per-type maximum.
        return (verified ? "" : "~") + count + "/?";
    }
}
