using System;
using Terraria;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.ModLoader;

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

    private static int? VerifiedCapacity(Player player, int type)
    {
        if (!ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ||
            !sample.minion || sample.sentry || !float.IsFinite(sample.minionSlots) || sample.minionSlots <= 0f)
            return null;
        return (int)Math.Clamp(Math.Floor((double)player.maxMinions / sample.minionSlots), 0, int.MaxValue);
    }

    // One bounded live owner/type scan per roster, independent of a stale
    // or negative native count cache. Only registered types are queried.
    internal sealed class Counts
    {
        private readonly Player player;
        private Dictionary<int, int> active;
        internal Counts(Player player) => this.player = player;
        internal int? Cached(int type) => type > 0 && type < player.ownedProjectileCounts.Length
            ? player.ownedProjectileCounts[type] : null;

        internal int? Count(int type)
        {
            if (type <= 0 || type >= ProjectileLoader.ProjectileCount) return null;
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

    internal readonly record struct Reading(int Projectile, string Source, int? Cached, int? Live, string Label);

    internal static Reading Read(Player player, int buff, Counts counts)
    {
        int type = SimpleVanilla(buff);
        bool verified = type > 0;
        string source = verified ? "vanilla-simple" : "unmapped";
        if (!verified)
        {
            type = buff switch
            {
                BuffID.StardustDragonMinion => ProjectileID.StardustDragon2,
                BuffID.AbigailMinion => ProjectileID.AbigailCounter,
                BuffID.StormTiger => ProjectileID.StormTigerGem,
                _ => 0
            };
            if (type > 0) source = "vanilla-proxy";
            else if (buff >= BuffID.Count)
                BuffSnapshot.TrySummonRosterLink(buff, out type, out source);
        }
        int? live = counts.Count(type);
        int? capacity = verified ? VerifiedCapacity(player, type) : null;
        return new(type, source, counts.Cached(type), live, SummonCountPolicy.Format(live, capacity, !verified));
    }

    internal static string Label(Player player, int buff, Counts counts)
    {
        var sample = HudRuntimeProfile.Begin(HudRuntimeProfile.Path.RosterMember);
        string label = Read(player, buff, counts).Label;
        sample.Complete();
        return label;
    }
}
