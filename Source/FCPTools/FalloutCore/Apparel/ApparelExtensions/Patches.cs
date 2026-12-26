using System.Reflection;
using HarmonyLib;

namespace FCP.Core;

[UsedImplicitly]
[HarmonyPatch(typeof(ApparelGraphicRecordGetter), nameof(ApparelGraphicRecordGetter.TryGetGraphicApparel))]
public static class ApparelGraphicRecordGetter_TryGetGraphicApparel_Patch
{
    public static void Prefix(Apparel apparel, ref BodyTypeDef bodyType)
    {
        BodyTypeDef overrideType = apparel.def.GetDisplayBodyType();
        bodyType = overrideType ?? bodyType;
    }
}

[UsedImplicitly]
[HarmonyPatch(typeof(PawnRenderNodeWorker), "AppendDrawRequests")]
public static class PawnRenderNodeWorker_AppendDrawRequests_Patch
{
    public static bool Prefix(PawnRenderNode node, PawnDrawParms parms, List<PawnGraphicDrawRequest> requests)
    {
        Pawn_ApparelTracker pawnApparel = parms.pawn.apparel;

        if (pawnApparel == null || !pawnApparel.AnyApparel)
            return true;

        bool isHead = node is PawnRenderNode_Head 
                      || node.parent is PawnRenderNode_Head;

        bool isBody = node is PawnRenderNode_Body 
                      || node.parent is PawnRenderNode_Body;

        if (!isHead && !isBody)
            return true;

        foreach (Apparel worn in pawnApparel.WornApparel)
        {
            if ((isHead && worn.def.ShouldHideHead()) ||
                (isBody && worn.def.ShouldHideBody()))
            {
                requests.Add(new PawnGraphicDrawRequest(node));
                return false;
            }
        }

        return true;
    }
}

[UsedImplicitly]
[HarmonyPatch]
public static class PawnRenderNodeWorker_Apparel_Head_Patch
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(PawnRenderNodeWorker_Apparel_Head), nameof(PawnRenderNodeWorker_Apparel_Head.CanDrawNow));
        yield return AccessTools.Method(typeof(PawnRenderNodeWorker_Apparel_Head), nameof(PawnRenderNodeWorker_Apparel_Head.HeadgearVisible));
    }

    // Both methods independently check the preference when drawing portraits.
    [HarmonyInfix(typeof(Prefs), nameof(Prefs.HatsOnlyOnMap), InnerTargetKind.Getter)]
    [HarmonyPostfix]
    public static void HatsOnlyOnMap_Postfix(ref bool __result, [HarmonyOuter] PawnDrawParms parms)
    {
        if (!__result || parms.pawn.apparel is not { AnyApparel: true } apparel)
            return;

        foreach (Apparel worn in apparel.WornApparel)
        {
            if (worn.def.ShouldHideHead())
            {
                __result = false;
                return;
            }
        }
    }
}
