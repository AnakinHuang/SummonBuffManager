using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Minions;

public sealed class MinionSpawnTracker : GlobalProjectile
{
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        if (!Main.dedServ && projectile.owner == Main.myPlayer)
        {
            ModContent.GetInstance<MinionPrioritySystem>().RecordSpawn(projectile);
            if (projectile.sentry) ModContent.GetInstance<SentryPrioritySystem>().RecordSpawn(projectile);
        }
    }

    public override void OnKill(Projectile projectile, int timeLeft)
    {
        if (!Main.dedServ && projectile.owner == Main.myPlayer)
        {
            ModContent.GetInstance<MinionPrioritySystem>().RecordDeath(projectile);
            if (projectile.sentry) ModContent.GetInstance<SentryPrioritySystem>().RecordDeath(projectile);
        }
    }
}
