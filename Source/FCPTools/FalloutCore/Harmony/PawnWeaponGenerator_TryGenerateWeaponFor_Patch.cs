using System.Reflection;
using HarmonyLib;

namespace FCP.Core;

[HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
[HarmonyPatch(typeof(PawnWeaponGenerator), "TryGenerateWeaponFor")]
public static class PawnWeaponGenerator_TryGenerateWeaponFor_Patch
{
    private static List<ThingStuffPair> removedPairs = new List<ThingStuffPair>();
    private static FieldInfo allWeaponPairsField;

    public static void Prefix(Pawn pawn)
    {
        var xenotype = pawn.genes?.Xenotype;

        allWeaponPairsField ??= typeof(PawnWeaponGenerator).GetField("allWeaponPairs", BindingFlags.NonPublic | BindingFlags.Static);
        var allWeaponPairs = (List<ThingStuffPair>)allWeaponPairsField.GetValue(null);
        for (int i = allWeaponPairs.Count - 1; i >= 0; i--)
        {
            ThingDef def = allWeaponPairs[i].thing;
            if ((xenotype != null && !def.CanUseByXenotype(xenotype)) || def.IsUniqueItemAndCreatedAlready())
            {
                removedPairs.Add(allWeaponPairs[i]);
                allWeaponPairs.RemoveAt(i);
            }
        }
    }

    public static void Finalizer()
    {
        if (removedPairs.Count == 0)
            return;

        var allWeaponPairs = (List<ThingStuffPair>)allWeaponPairsField.GetValue(null);
        allWeaponPairs.AddRange(removedPairs);
        removedPairs.Clear();
    }
}
