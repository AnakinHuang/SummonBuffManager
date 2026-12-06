using System;
using Terraria;
using Terraria.ID;
using System.Globalization;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

// Read-only current player counts. Simple vanilla identities cross-checked
// against SummonersAssociation 1.4; complex types use an explicit reviewed proxy or unknown.
// Numerator for source-reviewed primary or declared mod link is an observed projectile count,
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

    // Lazy per-roster fallback if the native cache reports a negative
    // sentinel. A single bounded owner/type scan, not one scan per member.
    internal sealed class Counts
    {
        private readonly Player player;
        private Dictionary<int, int> active;
        internal Counts(Player player) => this.player = player;

        internal int Count(int type)
        {
            if (type <= 0 || type >= player.ownedProjectileCounts.Length) return -1;
            int value = player.ownedProjectileCounts[type];
            if (value >= 0) return value;
            if (active == null)
            {
                active = new Dictionary<int, int>();
                for (int i = 0; i < Main.maxProjectiles && i < Main.projectile.Length; i++)
                {
                    var projectile = Main.projectile[i];
                    if (projectile == null || !projectile.active || projectile.owner != player.whoAmI)
                        continue;
                    active[projectile.type] = active.TryGetValue(projectile.type, out int count) ? count + 1 : 1;
                }
            }
            return active.TryGetValue(type, out int actual) ? actual : 0;
        }
    }

    internal static string Label(Player player, int buff, Counts counts)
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
            if (type == 0 && buff >= BuffID.Count && !BuffSnapshot.TrySummonRosterLink(buff, out type))
                return "?/?";
        }
        if (type <= 0 || type >= player.ownedProjectileCounts.Length) return "?/?";
        int count = counts.Count(type);
        if (count < 0) return "?/?";
        return verified ? VerifiedRatio(player, type, count) : "~" + count + "/?";
    }
}
