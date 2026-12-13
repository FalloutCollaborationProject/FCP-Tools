using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

internal static class AirshipRouteDrawer
{
    internal static void Draw(AirshipRoute route, Vector3 prev, PlanetTile tile)
    {
        // Line to current leg destination
        if (AirshipRoute.ValidDestination(route.CurrentLeg?.Destination, tile))
        {
            Vector3 next = Find.WorldGrid.GetTileCenter(route.CurrentLeg.ToTile);
            DrawWorldArc(prev, next);
            prev = next;
        }

        // Lines between remaining stops
        foreach (RouteLeg leg in route.RemainingLegs)
        {
            if (!AirshipRoute.ValidDestination(leg?.Destination, tile))
                continue;
            Vector3 next = Find.WorldGrid.GetTileCenter(leg.ToTile);
            DrawWorldArc(prev, next);
            prev = next;
        }
    }

    /// <summary>
    /// Draws an arc along the planet surface between two world positions,
    /// subdivided into small slerp segments so it follows the sphere curvature.
    /// </summary>
    private static void DrawWorldArc(Vector3 from, Vector3 to, float altitudeOffset = 0.08f)
    {
        float distance = GenMath.SphericalDistance(from.normalized, to.normalized);
        int segments = Mathf.Max(Mathf.CeilToInt(distance / 0.01f), 1);

        Vector3 prev = from + from.normalized * altitudeOffset;
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            Vector3 point = Vector3.Slerp(from, to, t);
            point += point.normalized * altitudeOffset;
            GenDraw.DrawWorldLineBetween(prev, point);
            prev = point;
        }
    }
}
