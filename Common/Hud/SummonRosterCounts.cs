using System;
using Terraria;
using Terraria.ID;
using System.Globalization;

namespace SummonBuffManager.Common.Hud;

// Read-only current player counts. Simple vanilla identities cross-checked
// against SummonersAssociation 1.4; complex types use an explicit reviewed proxy or unknown.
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

    private static string VerifiedRatio(Player player, int type, int count)
    {
        if (!ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ||
            !sample.minion || sample.sentry || !float.IsFinite(sample.minionSlots) || sample.minionSlots <= 0f)
            return count.ToString(CultureInfo.CurrentCulture) + "/?";
        // Source-reviewed simple summon: the displayed denominator is the
        // theoretical shared-budget capacity at its registered slot cost.
        // It is not a separate per-type or mod-imposed cap.
        int capacity = (int)Math.Min(int.MaxValue, Math.Floor((double)player.maxMinions / sample.minionSlots));
        return count.ToString(CultureInfo.CurrentCulture) + "/" + Math.Max(0, capacity);
    }

    internal static string Label(Player player, int buff)
    {
        int type = SimpleVanilla(buff);
        bool verified = type > 0;
        if (!verified)
        {
            // Growing and composite native summons use a reviewed primary
            // count proxy, not every body segment / counter / attack.
            type = buff switch
            {
                BuffID.StardustDragonMinion => ProjectileID.StardustDragon2,
                BuffID.AbigailMinion => ProjectileID.AbigailCounter,
                BuffID.StormTiger => ProjectileID.StormTigerGem,
                _ => 0
            };
            if (type == 0 && buff >= BuffID.Count && !BuffSnapshot.TryUniqueSummonLink(buff, out type))
                return "?/?";
        }
        if (type <= 0 || type >= player.ownedProjectileCounts.Length) return "?/?";
        int count = player.ownedProjectileCounts[type];
        return verified ? VerifiedRatio(player, type, count) : "~" + count + "/?";
    }
}
