using HarmonyLib;

namespace FCP.Core;

[HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
[HarmonyPatch(typeof(PawnWeaponGenerator), nameof(PawnWeaponGenerator.TryGenerateWeaponFor))]
public static class PawnWeaponGenerator_TryGenerateWeaponFor_Patch
{
    // Prefix skips workingWeapons.Add(w) in PawnWeaponGenerator for weapons this pawn must not receive.
    [HarmonyInfix(typeof(List<ThingStuffPair>), "Add", typeof(ThingStuffPair), Positions = [1])]
    [HarmonyPrefix]
    public static bool FilterCandidate(ThingStuffPair item, [HarmonyOuter] Pawn pawn)
    {
        ThingDef thingDef = item.thing;
        XenotypeDef xenotype = pawn.genes?.Xenotype;
        
        if (xenotype != null && !thingDef.CanUseByXenotype(xenotype))
            return false;

        if (thingDef.IsUniqueItemAndCreatedAlready())
            return false;

        return true;
    }
}
