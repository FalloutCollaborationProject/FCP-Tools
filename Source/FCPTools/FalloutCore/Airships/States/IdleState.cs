using System.Text;
using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

public class IdleState : AirshipState
{
    private WorldObject dockedAt;

    public IdleState() { } // For loading
    public IdleState(Airship airship) : base(airship) { }

    public override void OnEnter()
    {
        dockedAt = airship.Route?.LastStop
                   ?? Find.WorldObjects.SettlementAt(airship.Tile);

        if (!AirshipRoute.ValidDestination(dockedAt, airship.Tile))
            dockedAt = null;

        FCPLog.Verbose($"Airship idle at {dockedAt?.Label ?? "Unknown"}");
    }

    public override void AppendInspectString(StringBuilder builder)
    {
        builder.AppendLine("FCP_Airship_Idle".Translate());
        if (airship != null && AirshipRoute.ValidDestination(dockedAt, airship.Tile))
            builder.AppendLine("FCP_Airship_DockedAt".Translate(dockedAt.LabelCap));
    }

    public override void AppendDebugInspectString(StringBuilder builder)
        => builder.AppendLine($"[DEV] Tile: {airship?.Tile} | Dock ID: {dockedAt?.ID.ToString() ?? "None"}");

    internal override WorldObject Dock
        => dockedAt is { Destroyed: false } and not Airship ? dockedAt : null;

    public override Vector3 DrawPosition => Dock?.DrawPos ?? airship.TileCenter;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_References.Look(ref dockedAt, "dockedAt");
    }
}
