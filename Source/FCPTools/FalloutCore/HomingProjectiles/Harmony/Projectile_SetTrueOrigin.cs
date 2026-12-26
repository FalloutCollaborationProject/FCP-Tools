using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace FCP.Core;

[HarmonyPatch]
public static class Projectile_SetTrueOrigin
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(Projectile), "CheckForFreeInterceptBetween");
        yield return AccessTools.Method(typeof(Projectile), "CheckForFreeIntercept");
        yield return AccessTools.Method(typeof(Projectile), "ImpactSomething");
    }

    [HarmonyInfix(typeof(VerbUtility), nameof(VerbUtility.InterceptChanceFactorFromDistance),
        typeof(Vector3), typeof(IntVec3))]
    [HarmonyPrefix]
    public static void ChangeOrigin(ref Vector3 origin, [HarmonyOuter] Projectile __instance)
    {
        if (__instance.IsHomingProjectile(out CompHomingProjectile comp))
            origin = comp.originLaunchCell;
    }
}
