using System.Text;
using UnityEngine;

namespace FCP.Core;

public class TravellingState : AirshipState
{
    private Vector3 startPos;
    private Vector3 endPos;
    private float travelProgress;
    private float progressPerTick;
    private const float TravelSpeed = 0.00025f;

    public float TravelProgress => Mathf.Clamp01(travelProgress);

    public TravellingState() { } // For loading
    public TravellingState(Airship airship) : base(airship) { }

    public override void OnEnter()
    {
        // WorldObject.Tile retains the departure tile until arrival, including across saves.
        Redirect(airship.TileCenter);
    }

    internal void Redirect(Vector3 origin)
    {
        AirshipRoute route = airship.Route;

        startPos = origin;
        endPos = Find.WorldGrid.GetTileCenter(route.CurrentLeg.ToTile);
        travelProgress = 0f;
        progressPerTick = CalculateTravelRate();

        FCPLog.Verbose($"Airship departing: {route.CurrentLeg.Origin?.Label ?? "Unknown"} " +
                       $"-> {route.CurrentLeg.Destination?.Label ?? "Unknown"}");
    }

    public override void OnExit()
    {
        travelProgress = 1f;
    }

    private int RemainingTicks => Mathf.CeilToInt((1f - TravelProgress) / progressPerTick);

    public override void AppendInspectString(StringBuilder builder)
    {
        builder.AppendLine("FCP_Airship_Travelling".Translate());
        base.AppendInspectString(builder);
        var destination = airship?.Route?.CurrentLeg?.Destination;
        if (destination == null || !AirshipRoute.ValidDestination(destination, airship.Tile))
            return;

        builder.AppendLine("FCP_Airship_Destination".Translate(destination.LabelCap));
        builder.AppendLine("FCP_Airship_Progress".Translate(TravelProgress.ToStringPercent("F0")));
        if (progressPerTick > 0f)
            builder.AppendLine("FCP_Airship_Arrival".Translate(RemainingTicks.ToStringTicksToPeriod()));
    }

    public override void AppendDebugInspectString(StringBuilder builder)
    {
        var leg = airship?.Route?.CurrentLeg;
        if (leg == null || !AirshipRoute.ValidDestination(leg.Destination, airship.Tile))
            return;

        builder.AppendLine($"[DEV] Tile: {airship.Tile} → {leg.ToTile}");
        if (progressPerTick > 0f)
            builder.AppendLine($"[DEV] Progress: {TravelProgress * 100f:F3}% ({RemainingTicks} ticks remaining)");
    }

    public override Vector3 DrawPosition
        => Vector3.Slerp(startPos, endPos, travelProgress);

    public override void Tick(int delta)
    {
        travelProgress += progressPerTick * delta;
        if (travelProgress < 1f) return;

        travelProgress = 1f;
        FCPLog.Verbose($"Airship arrived at {airship.Route.CurrentLeg?.Destination?.Label ?? "Unknown"}");
        airship.Arrive();
    }

    public override void PostLoadInit(Airship airship)
    {
        base.PostLoadInit(airship);
        progressPerTick = CalculateTravelRate();
    }

    private float CalculateTravelRate()
    {
        if (startPos == endPos) return 1f;

        float distance = GenMath.SphericalDistance(startPos.normalized, endPos.normalized);
        return distance == 0f ? 1f : TravelSpeed / distance;
    }

    public override void ExposeData()
    {
        Scribe_Values.Look(ref startPos, "travelStartPos");
        Scribe_Values.Look(ref endPos, "travelEndPos");
        Scribe_Values.Look(ref travelProgress, "travelProgress");
    }
}
