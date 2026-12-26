using RimWorld;
using Verse;
using Verse.AI;

namespace FCP.Core.Robotics
{
    public class WorkGiver_LoadLibertyPrimeBomb : WorkGiver_Scanner
    {
        public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(ThingDefOf_LibertyPrime.FCP_LibertyPrime);

        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!(t is Pawn prime) || prime.Faction != pawn.Faction || !JobDriver_LoadLibertyPrimeBomb.HasEmptySlot(prime))
            {
                return false;
            }

            if (!pawn.CanReserve(prime, 1, -1, null, forced))
            {
                return false;
            }

            if (!forced && GenHostility.AnyHostileActiveThreatToPlayer(prime.Map))
            {
                return false;
            }

            if (FindBomb(pawn) == null)
            {
                JobFailReason.Is("FCP_LoadBomb_NoneAvailable".Translate());
                return false;
            }
            return true;
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Thing bomb = FindBomb(pawn);
            if (bomb == null)
            {
                return null;
            }

            Job job = JobMaker.MakeJob(JobDefOf_Robotics.FCP_LoadLibertyPrimeBomb, t, bomb);
            job.count = 1;
            return job;
        }

        private static Thing FindBomb(Pawn pawn)
        {
            return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(ThingDefOf_LibertyPrime.FCP_Item_LibertyPrime_Bomb),
                PathEndMode.ClosestTouch, TraverseParms.For(pawn), 9999f, x => !x.IsForbidden(pawn) && pawn.CanReserve(x));
        }
    }
}
