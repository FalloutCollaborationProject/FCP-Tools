using Verse.AI;

namespace FCP.Core;

public class JobGiver_ReactToDistantThreat : ThinkNode_JobGiver
{
    private const float minEnemySearchDist = 3f;
    private const float searchRangeMargin = 5f;

    protected override Job TryGiveJob(Pawn pawn)
    {
        if (!IsValidPawnForReaction(pawn))
            return null;

        if (IsCurrentlyReacting(pawn))
            return null;

        Ability ability = GetRandomCastableAbility(pawn);
        if (ability?.verb == null)
            return null;

        Pawn attacker = FindAttacker(pawn, ability.verb.verbProps.range + searchRangeMargin);

        if (attacker == null ||
            attacker.IsPsychologicallyInvisible() ||
            PawnUtility.PlayerForcedJobNowOrSoon(pawn))
            return null;

        return CreateAbilityJob(attacker, ability);
    }

    private static bool IsValidPawnForReaction(Pawn pawn)
    {
        return !pawn.Downed && !pawn.Dead &&
               pawn.RaceProps.Animal && pawn.abilities != null &&
               pawn.Faction is not { IsPlayer: true };
    }

    private static bool IsCurrentlyReacting(Pawn pawn)
    {
        Job curJob = pawn.CurJob;
        return curJob != null && pawn.jobs.curDriver is JobDriver_AICastAbilityAtTarget;
    }

    private Pawn FindAttacker(Pawn pawn, float searchDist)
    {
        return (Pawn)AttackTargetFinder.BestAttackTarget(pawn,
            TargetScanFlags.NeedThreat | TargetScanFlags.NeedLOSToPawns | TargetScanFlags.NeedAutoTargetable,
            thing => thing is Pawn enemyPawn && pawn.HostileTo(enemyPawn),
            minEnemySearchDist, searchDist, pawn.Position, searchDist,
            false, false);
    }

    private static Ability GetRandomCastableAbility(Pawn pawn)
    {
        List<Ability> abilities = pawn.abilities.abilities;
        Ability chosen = null;
        int castable = 0;
        for (int i = 0; i < abilities.Count; i++)
        {
            if (!abilities[i].CanCast)
                continue;
            castable++;
            if (Rand.Range(0, castable) == 0)
                chosen = abilities[i];
        }
        return chosen;
    }

    private static Job CreateAbilityJob(Pawn attacker, Ability ability)
    {
        Job job = JobMaker.MakeJob(FCPDefOf.FCP_AICastAbilityAtTarget, attacker);
        job.locomotionUrgency = LocomotionUrgency.Jog;
        job.ability = ability;
        job.verbToUse = ability.verb;
        return job;
    }
}