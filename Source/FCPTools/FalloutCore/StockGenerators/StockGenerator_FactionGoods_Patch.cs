using System.Reflection;
using HarmonyLib;

namespace FCP.Core;

[HarmonyPatch]
public static class StockGenerator_FactionGoods_Patch
{
    private static readonly HashSet<string> SharedMods = ["rick.fcp.wastelanders", "rick.fcp.vaulttec"];

    private static HashSet<ModContentPack> factionMods;

    private static HashSet<ModContentPack> FactionMods => factionMods ??= DefDatabase<FactionDef>.AllDefs
        .Where(f => !f.hidden && f.modContentPack != null && f.modContentPack.PackageId.StartsWith("rick.fcp.") && !SharedMods.Contains(f.modContentPack.PackageId))
        .Select(f => f.modContentPack)
        .ToHashSet();

    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(StockGenerator_Category), nameof(StockGenerator.GenerateThings));
        yield return AccessTools.Method(typeof(StockGenerator_Tag), nameof(StockGenerator.GenerateThings));
        yield return AccessTools.Method(typeof(StockGenerator_MiscItems), nameof(StockGenerator.GenerateThings));
    }

    public static IEnumerable<Thing> Postfix(IEnumerable<Thing> __result, StockGenerator __instance)
    {
        ModContentPack traderMod = __instance.trader?.modContentPack;
        foreach (Thing thing in __result)
        {
            ModContentPack thingMod = thing.def.modContentPack;
            if (thingMod != traderMod && FactionMods.Contains(thingMod))
                thing.Destroy();
            else
                yield return thing;
        }
    }
}
