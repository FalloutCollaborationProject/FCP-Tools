using FCP.Core.Access;
using UnityEngine;

namespace FCP.Core;

public static class HomingProjectileUtility
{
    extension(Projectile projectile)
    {
        public void SetDestination(Vector3 destination)
        {
            if ((projectile.P_Destination.Yto0() - destination.Yto0()).sqrMagnitude < 0.01f)
                return;

            Vector3 position = projectile.ExactPosition;
            position.y = projectile.P_Origin.y;
            if (projectile.Map != null && !position.InBounds(projectile.Map))
                return;

            projectile.P_Origin = position;
            projectile.P_Destination = destination;
            projectile.P_TicksToImpact = Mathf.CeilToInt(projectile.P_StartingTicksToImpact - 1f);
        }

        public bool IsHomingProjectile(out CompHomingProjectile comp)
        {
            comp = projectile.GetComp<CompHomingProjectile>();
            return comp != null;
        }
    }
}
