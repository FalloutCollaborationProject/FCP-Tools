using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

internal static class AirshipDockLayout
{
    internal static Vector3 Position(Airship ship, WorldObject dock)
    {
        Vector3 center = dock.DrawPos;
        IReadOnlyList<Airship> fleet = Find.Airships.AllAirships;
        int slot = 0;
        foreach (Airship other in fleet)
        {
            if (other.ID < ship.ID && other.Dock == dock)
                slot++;
        }

        // Keep the offset camera-relative even while paused. Only DrawPos changes.
        Camera camera = Find.WorldCamera;
        Vector3 right = camera.transform.right;
        Vector3 up = camera.transform.up;
        float spacing = 0.55f * Find.WorldGrid.AverageTileSize;
        if (ExpandableWorldObjectsUtility.IsExpanded(ship))
        {
            // Expanded icons have a fixed UI hit box independent of world zoom.
            float width = 30f * ship.def.expandingIconDrawSize;
            if (ship.ExpandMore)
                width *= Mathf.Lerp(1f, 1.35f, ExpandableWorldObjectsUtility.ExpandMoreTransitionPct);

            float spacingOnScreen = (GenWorldUI.WorldToUIPosition(center + right * spacing)
                                - GenWorldUI.WorldToUIPosition(center)).magnitude;
            if (spacingOnScreen > 0f)
                spacing *= Mathf.Max(1f, (width * 0.75f + 2f) / spacingOnScreen);
        }

        Vector2 offset = SlotOffset(slot);
        Vector3 shifted = center + (right * offset.x + up * offset.y) * spacing;
        return shifted.normalized * center.magnitude;
    }

    // Fill the four corners first, then the edges of each successive square.
    private static Vector2 SlotOffset(int slot)
    {
        int ring = 1;
        while (slot >= 8 * ring)
        {
            slot -= 8 * ring;
            ring++;
        }

        int side = slot % 4;
        int along = ring - slot / 4;
        return side switch
        {
            0 => new Vector2(along, ring),
            1 => new Vector2(ring, -along),
            2 => new Vector2(-along, -ring),
            _ => new Vector2(-ring, along)
        };
    }
}
