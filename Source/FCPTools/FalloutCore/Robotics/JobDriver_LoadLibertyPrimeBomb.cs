using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FCP.Core.Robotics
{
    public class JobDriver_LoadLibertyPrimeBomb : JobDriver
    {
        private const int LoadTicks = 600;

        private Pawn Prime => (Pawn)job.GetTarget(TargetIndex.A).Thing;

        public static Ability BombAbility(Pawn prime)
        {
            return prime.abilities?.GetAbility(AbilityDefOf_LibertyPrime.FCP_Ability_LibertyPrime_Bomb);
        }

        public static bool HasEmptySlot(Pawn prime)
        {
            Ability ability = BombAbility(prime);
            return ability != null && ability.RemainingCharges < ability.maxCharges;
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(Prime, job, 1, -1, null, errorOnFailed) && pawn.Reserve(job.GetTarget(TargetIndex.B), job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOn(() => !HasEmptySlot(Prime));

            yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.B);
            yield return Toils_Haul.StartCarryThing(TargetIndex.B);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            Toil load = Toils_General.Wait(LoadTicks);
            load.AddPreInitAction(() => PawnUtility.ForceWait(Prime, LoadTicks, pawn));
            load.WithProgressBarToilDelay(TargetIndex.A);
            load.FailOnCannotTouch(TargetIndex.A, PathEndMode.Touch);
            yield return load;

            yield return new Toil
            {
                initAction = () =>
                {
                    BombAbility(Prime).RemainingCharges++;
                    pawn.carryTracker.DestroyCarriedThing();
                },
                defaultCompleteMode = ToilCompleteMode.Instant,
            };
        }
    }
}
