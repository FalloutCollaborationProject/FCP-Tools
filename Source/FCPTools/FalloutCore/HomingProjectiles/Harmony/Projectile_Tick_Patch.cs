using FCP.Core.Access;
using HarmonyLib;
using UnityEngine;

namespace FCP.Core;

[HotSwappable]
[HarmonyPatch(typeof(Projectile), "Tick")]
public static class Projectile_Tick_Patch
{
    public static void Postfix(Projectile __instance)
    {
        if (!__instance.IsHomingProjectile(out CompHomingProjectile homingProjectile)) 
            return;
        
        if (homingProjectile.CanChangeTrajectory(out bool delayTurning))
        {
            __instance.SetDestination(__instance.intendedTarget.CenterVector3);
        }
        else if (delayTurning)
        {
            Vector3 position = __instance.ExactPosition;
            if ((position.Yto0() - __instance.P_Destination.Yto0()).sqrMagnitude <= 9f)
            {
                Vector3 offset = (Vector3.forward * 3f).RotatedBy(__instance.ExactRotation.eulerAngles.y);
                Vector3 newDest = position + offset;
                __instance.SetDestination(newDest);
            }
        }

        if (!__instance.Destroyed && homingProjectile.Props.lifetimeTicks > 0 &&
            Find.TickManager.TicksGame - homingProjectile.launchTick > homingProjectile.Props.lifetimeTicks)
        {
            __instance.P_ImpactSomething();
        }
    }
}
