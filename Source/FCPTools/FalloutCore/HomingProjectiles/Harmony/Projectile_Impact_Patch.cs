using HarmonyLib;
using UnityEngine;

namespace FCP.Core;

[HarmonyPatch(typeof(Projectile), "Impact")]
public static class Projectile_Impact_Patch
{
    private const float homingCheckRadius = 3f;

    public static bool Prefix(Projectile __instance, ref Thing hitThing)
    {
        if (!__instance.IsHomingProjectile(out CompHomingProjectile comp)) 
            return true;

        if (hitThing == __instance.intendedTarget.Thing) 
            return true;
        
        foreach (Thing thing in GenRadial.RadialDistinctThingsAround(__instance.Position, __instance.Map, homingCheckRadius, true))
        {
            if (thing != __instance.intendedTarget.Thing) 
                continue;
            
            if (Vector3.Distance(thing.DrawPos.Yto0(), __instance.ExactPosition.Yto0()) <= 0.5f) 
                hitThing = thing;
        }
        return true;
    }
}
