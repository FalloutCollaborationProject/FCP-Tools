using System.Reflection;
using HarmonyLib;

namespace FCP.Core;

[HarmonyPatch]
public static class StockGenerator_MiscItems_SelectionWeight_Patch
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(StockGenerator_MiscItems), "SelectionWeight");
        yield return AccessTools.Method(typeof(StockGenerator_MarketValue), "SelectionWeight");
    }

    public static void Postfix(ThingDef thingDef, ref float __result)
    {
        if (thingDef.IsUniqueItemAndCreatedAlready())
        {
            __result = 0f;
        }
    }
}
