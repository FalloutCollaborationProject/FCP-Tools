using HarmonyLib;

namespace FCP.Core;

[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CanStartNow), MethodType.Getter)]
public static class ResearchProjectDef_CanStartNow_Patch
{
    public static void Postfix(ResearchProjectDef __instance, ref bool __result)
    {
        if (__result && __instance.HasModExtension<ItemOnlyResearchExtension>())
            __result = false;
    }
}
