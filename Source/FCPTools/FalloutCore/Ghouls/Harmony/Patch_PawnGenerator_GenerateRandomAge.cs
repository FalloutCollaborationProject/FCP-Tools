using HarmonyLib;

namespace FCP.Core.Ghouls;

[HarmonyPatch(typeof(PawnGenerator), "GenerateRandomAge")]
public static class Patch_PawnGenerator_GenerateRandomAge
{
    public static void Prefix(Pawn pawn, ref PawnGenerationRequest request)
    {
        if (request.FixedBiologicalAge.HasValue || request.BiologicalAgeRange.HasValue
            || request.AllowedDevelopmentalStages != DevelopmentalStage.Adult)
            return;

        var kind = pawn.kindDef;
        var curve = pawn.RaceProps.ageGenerationCurve;
        if (kind == null || curve == null || kind.maxGenerationAge >= 999999
            || kind.maxGenerationAge <= curve.Points[curve.PointsCount - 1].x)
            return;

        // Genes are assigned after age. Only bypass the race curve for guaranteed ghouls.
        // Vanilla tribal chiefs also have a high maximum (999), but use the human curve.
        var xenotype = request.ForcedXenotype;
        if (xenotype == null)
        {
            if (request.ForcedCustomXenotype != null || request.ForceBaselinerChance > 0f
                || !request.AllowedXenotypes.NullOrEmpty() || kind.useFactionXenotypes
                || kind.xenotypeSet is not { Count: 1 } set || set[0].chance < 1f)
                return;

            xenotype = set[0].xenotype;
        }

        if (xenotype == null || (xenotype != FCPDefOf.FCP_Xenotype_Ghoul
            && xenotype != FCPDefOf.FCP_Xenotype_Ghoul_Glowing_One
            && xenotype != FCPDefOf.FCP_Xenotype_Ghoul_Feral))
            return;

        request.FixedBiologicalAge = Rand.Range((float)kind.minGenerationAge, kind.maxGenerationAge);
    }
}
