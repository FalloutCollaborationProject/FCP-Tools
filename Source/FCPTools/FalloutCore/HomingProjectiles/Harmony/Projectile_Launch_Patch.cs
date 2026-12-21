using System;
using FCP.Core.Access;
using HarmonyLib;
using UnityEngine;

namespace FCP.Core;

[HarmonyPatch(typeof(Projectile), "Launch", new Type[]
{
    typeof(Thing),
    typeof(Vector3),
    typeof(LocalTargetInfo),
    typeof(LocalTargetInfo),
    typeof(ProjectileHitFlags),
    typeof(bool),
    typeof(Thing),
    typeof(ThingDef)
})]

public static class Projectile_Launch_Patch
{
    public static void Postfix(Projectile __instance, Thing launcher, Vector3 origin, ref LocalTargetInfo usedTarget,
        LocalTargetInfo intendedTarget, bool preventFriendlyFire, Thing equipment, ThingDef targetCoverDef)
    {
        if (!__instance.IsHomingProjectile(out CompHomingProjectile homingProjectile))
            return;

        __instance.usedTarget = __instance.intendedTarget;
        __instance.SetDestination(__instance.intendedTarget.CenterVector3 + homingProjectile.DispersionOffset);
        homingProjectile.originLaunchCell = __instance.P_Origin;
        homingProjectile.launchTick = Find.TickManager.TicksGame;
    }
}
