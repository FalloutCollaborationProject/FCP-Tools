using System.Text;
using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

public class AtStopState : AirshipState
{
    private int arrivedTick;
    private WorldObject currentStop;

    public AtStopState() { } // For loading
    public AtStopState(Airship airship) : base(airship) { }

    public override void OnEnter()
    {
        arrivedTick = GenTicks.TicksGame;
        currentStop = airship.Route.CurrentLeg.Destination;
        airship.Route.CompleteCurrentLeg();
        airship.Tile = currentStop.Tile;

        airship.Route.OnArriveAtStop(airship, currentStop);

        FCPLog.Verbose($"Airship docked at {currentStop?.Label ?? "Unknown"}");
    }

    public override void OnExit()
    {
        currentStop = null;
    }

    private int ElapsedTicks => Math.Max(0, GenTicks.TicksGame - arrivedTick);

    public override void AppendInspectString(StringBuilder builder)
    {
        builder.AppendLine("FCP_Airship_Docked".Translate());
        base.AppendInspectString(builder);
        if (airship?.Route is not { } route || !AirshipRoute.ValidDestination(currentStop, airship.Tile))
            return;

        builder.AppendLine("FCP_Airship_DockedAt".Translate(currentStop.LabelCap));
        var next = route.PreviewNextStop(airship.Tile);
        if (next != null)
            builder.AppendLine("FCP_Airship_Next".Translate(next.LabelCap));

        int remaining = Math.Max(0, route.GetDwellTicks(currentStop) - ElapsedTicks);
        string key = next == null ? "FCP_Airship_Remaining" : "FCP_Airship_Departure";
        builder.AppendLine(key.Translate(remaining.ToStringTicksToPeriod()));
    }

    public override void AppendDebugInspectString(StringBuilder builder)
    {
        if (airship?.Route is { } route && AirshipRoute.ValidDestination(currentStop, airship.Tile))
            builder.AppendLine($"[DEV] Arrival tick: {arrivedTick} | Dwell: {ElapsedTicks}/{route.GetDwellTicks(currentStop)} ticks");
    }

    internal override WorldObject Dock
        => currentStop is { Destroyed: false } and not Airship ? currentStop : null;

    public override Vector3 DrawPosition => Dock?.DrawPos ?? airship.TileCenter;

    public override void Tick(int delta)
    {
        if (!AirshipRoute.ValidDestination(currentStop, airship.Tile))
        {
            airship.Depart();
            return;
        }

        int dwellTicks = airship.Route.GetDwellTicks(currentStop);
        if (GenTicks.TicksGame < arrivedTick + dwellTicks)
            return;

        airship.Depart();
    }

    public override void ExposeData()
    {
        Scribe_Values.Look(ref arrivedTick, "arrivalTick", -1);
        Scribe_References.Look(ref currentStop, "currentSettlement");
    }
}
