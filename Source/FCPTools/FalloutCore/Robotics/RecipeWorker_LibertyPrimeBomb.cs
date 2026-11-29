using RimWorld;
using Verse;

namespace FCP.Core.Robotics
{
    public class RecipeWorker_LibertyPrimeBomb : RecipeWorker
    {
        public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
        {
            foreach (Thing prime in thing.Map.listerThings.ThingsOfDef(ThingDefOf_LibertyPrime.FCP_LibertyPrime))
            {
                if (prime.Faction == Faction.OfPlayer)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
