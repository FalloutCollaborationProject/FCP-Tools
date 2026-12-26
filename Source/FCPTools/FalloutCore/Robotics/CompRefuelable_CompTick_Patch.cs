using HarmonyLib;
using RimWorld;
using Verse;

namespace FCP.Core.Robotics
{
    [HarmonyPatch(typeof(CompRefuelable), nameof(CompRefuelable.CompTick))]
    public static class CompRefuelable_CompTick_Patch
    {
        public static bool Prefix(CompRefuelable __instance)
        {
            return !(__instance.parent is Pawn pawn) || RobotUtility.IsPoweredOn(pawn);
        }
    }
}
