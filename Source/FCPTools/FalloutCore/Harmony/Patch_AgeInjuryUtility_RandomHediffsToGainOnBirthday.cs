using HarmonyLib;

namespace FCP.Core;

// Both generated and live birthdays use this overload. Physical injuries are rolled separately.
[HarmonyPatch(typeof(AgeInjuryUtility), nameof(AgeInjuryUtility.RandomHediffsToGainOnBirthday),
    typeof(Pawn), typeof(float))]
internal static class Patch_AgeInjuryUtility_RandomHediffsToGainOnBirthday
{
    private static bool Prefix(Pawn pawn, ref IEnumerable<HediffGiver_Birthday> __result)
    {
        if (pawn.genes == null)
            return true;

        foreach (var gene in pawn.genes.GenesListForReading)
        {
            if (gene.def.GetModExtension<LongevityExtension>()?.preventAgeRelatedDiseases != true || !gene.Active)
                continue;

            __result = Array.Empty<HediffGiver_Birthday>();
            return false;
        }

        return true;
    }
}
