using HarmonyLib;
using UnityEngine;
// ReSharper disable InconsistentNaming

namespace FCP.Core.Access;

[StaticConstructorOnStartup]
internal static class ProjectileAccess
{
    private static readonly AccessTools.FieldRef<Projectile, Vector3> Origin =
        AccessTools.FieldRefAccess<Projectile, Vector3>("origin");
    
    private static readonly AccessTools.FieldRef<Projectile, Vector3> Destination =
        AccessTools.FieldRefAccess<Projectile, Vector3>("destination");
    
    private static readonly AccessTools.FieldRef<Projectile, int> TicksToImpact =
        AccessTools.FieldRefAccess<Projectile, int>("ticksToImpact");
    
    private static readonly Func<Projectile, float> StartingTicksToImpact =
        AccessTools.MethodDelegate<Func<Projectile, float>>(
            AccessTools.PropertyGetter(typeof(Projectile), "StartingTicksToImpact"));
    
    private static readonly Action<Projectile> ImpactSomething =
        AccessTools.MethodDelegate<Action<Projectile>>(
            AccessTools.Method(typeof(Projectile), "ImpactSomething"), virtualCall: true);

    static ProjectileAccess() {}

    extension(Projectile projectile)
    {
        internal Vector3 P_Origin
        {
            get => Origin(projectile);
            set => Origin(projectile) = value;
        }

        internal Vector3 P_Destination
        {
            get => Destination(projectile);
            set => Destination(projectile) = value;
        }

        internal int P_TicksToImpact
        {
            get => TicksToImpact(projectile);
            set => TicksToImpact(projectile) = value;
        }

        internal float P_StartingTicksToImpact => StartingTicksToImpact(projectile);

        internal void P_ImpactSomething() => ImpactSomething(projectile);
    }
}
