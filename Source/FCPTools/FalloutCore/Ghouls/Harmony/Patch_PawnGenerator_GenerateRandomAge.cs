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

        request.FixedBiologicalAge = Rand.Range((float)kind.minGenerationAge, kind.maxGenerationAge);
    }
}
