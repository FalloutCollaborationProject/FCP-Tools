using RimWorld;
using Verse;

namespace FCP.Core.Robotics
{
    [DefOf]
    public static class ThingDefOf_Robotics
    {
        [MayRequire("Rick.FCP.Robotics")]
        public static ThingDef FCP_Building_RobotBed;

        static ThingDefOf_Robotics()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ThingDefOf_Robotics));
        }
    }

    [DefOf]
    public static class ThingDefOf_SentryBot
    {
        [MayRequire("Rick.FCP.Robotics")]
        public static ThingDef FCP_SentryBot;

        static ThingDefOf_SentryBot()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ThingDefOf_SentryBot));
        }
    }

    [DefOf]
    public static class ThingDefOf_LibertyPrime
    {
        [MayRequire("Rick.FCP.Robotics")]
        public static ThingDef FCP_LibertyPrime;

        [MayRequire("Rick.FCP.Robotics")]
        public static ThingDef FCP_Item_LibertyPrime_Bomb;

        static ThingDefOf_LibertyPrime()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ThingDefOf_LibertyPrime));
        }
    }

    [DefOf]
    public static class AbilityDefOf_LibertyPrime
    {
        [MayRequire("Rick.FCP.Robotics")]
        public static AbilityDef FCP_Ability_LibertyPrime_Bomb;

        static AbilityDefOf_LibertyPrime()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(AbilityDefOf_LibertyPrime));
        }
    }
}
