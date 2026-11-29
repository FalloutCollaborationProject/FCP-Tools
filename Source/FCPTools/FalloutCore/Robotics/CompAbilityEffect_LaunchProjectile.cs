using RimWorld;
using Verse;

namespace FCP.Core.Robotics
{
    public class CompProperties_AbilityLaunchProjectile : CompProperties_AbilityEffect
    {
        public ThingDef projectileDef;
        public float aiAvoidFriendlyFireRadius;
        public int aiMinEnemiesInRadius;
        public int aiMinTicksBetweenCasts;

        public CompProperties_AbilityLaunchProjectile()
        {
            compClass = typeof(CompAbilityEffect_LaunchProjectile);
        }
    }

    public class CompAbilityEffect_LaunchProjectile : CompAbilityEffect
    {
        public new CompProperties_AbilityLaunchProjectile Props => (CompProperties_AbilityLaunchProjectile)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);

            if (Props.projectileDef == null)
            {
                return;
            }

            Pawn pawn = parent.pawn;
            Projectile projectile = (Projectile)GenSpawn.Spawn(ThingMaker.MakeThing(Props.projectileDef), pawn.Position, pawn.Map);
            projectile.Launch(pawn, pawn.DrawPos, target, target, ProjectileHitFlags.IntendedTarget);
        }

        public override bool AICanTargetNow(LocalTargetInfo target)
        {
            if (Find.TickManager.TicksGame < parent.lastCastTick + Props.aiMinTicksBetweenCasts)
            {
                return false;
            }

            float radius = Props.aiAvoidFriendlyFireRadius;
            if (radius <= 0f)
            {
                return true;
            }

            Pawn pawn = parent.pawn;
            if (pawn.Position.InHorDistOf(target.Cell, radius + 2f))
            {
                return false;
            }

            int enemies = 0;
            foreach (Thing thing in GenRadial.RadialDistinctThingsAround(target.Cell, pawn.Map, radius, true))
            {
                if (thing.Faction == null || !(thing is Pawn || thing is Building))
                {
                    continue;
                }
                if (!thing.HostileTo(pawn))
                {
                    return false;
                }
                if (thing is Pawn other && !other.Downed)
                {
                    enemies++;
                }
            }
            return enemies >= Props.aiMinEnemiesInRadius;
        }
    }
}
