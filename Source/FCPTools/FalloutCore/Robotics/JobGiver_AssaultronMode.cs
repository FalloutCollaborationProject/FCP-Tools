using RimWorld;
using Verse;
using Verse.AI;

namespace FCP.Core.Robotics
{
    public class JobGiver_AssaultronMode : JobGiver_AIFightEnemy
    {
        private const float FollowRadius = 6f;

        protected override Job TryGiveJob(Pawn pawn)
        {
            Job combatOverrideJob = RobotUtility.TryGiveCombatOverrideJob(pawn);
            if (combatOverrideJob != null)
            {
                return combatOverrideJob;
            }

            CompRobotUpgrade upgradeComp = pawn.GetComp<CompRobotUpgrade>();
            if (upgradeComp?.PendingBench != null)
            {
                if (!upgradeComp.PendingBench.Spawned)
                {
                    upgradeComp.PendingBench = null;
                }
                else
                {
                    return JobMaker.MakeJob(JobDefOf_Robotics.FCP_RobotDock, upgradeComp.PendingBench);
                }
            }

            if (!RobotUtility.IsPoweredOn(pawn))
            {
                return null;
            }

            if (pawn.Faction != Faction.OfPlayer)
            {
                return base.TryGiveJob(pawn);
            }

            CompRefuelable fuel = pawn.GetComp<CompRefuelable>();
            if (fuel != null && !fuel.HasFuel)
            {
                return base.TryGiveJob(pawn);
            }

            CompAssaultronMode modeComp = pawn.GetComp<CompAssaultronMode>();
            if (modeComp == null)
            {
                return null;
            }

            if (modeComp.Mode == AssaultronMode.GuardPawn && modeComp.GuardedPawn != null && modeComp.GuardedPawn.Spawned)
            {
                Job fightJob = base.TryGiveJob(pawn);
                if (fightJob != null)
                {
                    return fightJob;
                }
                if (!pawn.Position.InHorDistOf(modeComp.GuardedPawn.Position, FollowRadius))
                {
                    return RobotUtility.FollowJob(modeComp.GuardedPawn.Position);
                }
                return RobotUtility.GuardWaitJob();
            }

            if (modeComp.Mode == AssaultronMode.Assault)
            {
                return base.TryGiveJob(pawn);
            }

            return base.TryGiveJob(pawn) ?? RobotUtility.GuardAreaJob(pawn);
        }

        protected override bool ExtraTargetValidator(Pawn pawn, Thing target)
        {
            if (!base.ExtraTargetValidator(pawn, target))
            {
                return false;
            }

            CompAssaultronMode modeComp = pawn.GetComp<CompAssaultronMode>();
            if (modeComp?.Mode == AssaultronMode.Assault)
            {
                return true;
            }

            if (modeComp?.Mode == AssaultronMode.GuardPawn && modeComp.GuardedPawn != null)
            {
                return RobotUtility.IsGuardTarget(pawn, target.Position, modeComp.GuardedPawn.Position);
            }

            return RobotUtility.IsGuardTarget(pawn, target.Position);
        }

        protected override bool TryFindShootingPosition(Pawn pawn, out IntVec3 dest, Verb verbToUse = null)
        {
            Thing enemyTarget = pawn.mindState.enemyTarget;
            Verb verb = verbToUse ?? pawn.TryGetAttackVerb(enemyTarget, !pawn.IsColonist);
            if (verb == null)
            {
                dest = IntVec3.Invalid;
                return false;
            }

            return CastPositionFinder.TryFindCastPosition(new CastPositionRequest
            {
                caster = pawn,
                target = enemyTarget,
                verb = verb,
                maxRangeFromTarget = 9999f,
                locus = pawn.Position,
                maxRangeFromLocus = 9999f,
                wantCoverFromTarget = verb.EffectiveRange > 7f,
            }, out dest);
        }
    }
}
