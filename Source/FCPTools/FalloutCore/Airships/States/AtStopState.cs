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
        currentStop = airship.Route.CurrentLeg.toObject;
        airship.Route.CompleteCurrentLeg();
        airship.Tile = currentStop.Tile;

        airship.Route.OnArriveAtStop(airship, currentStop);

        FCPLog.Verbose($"Airship docked at {currentStop?.Label ?? "Unknown"}");
    }

    public override void OnExit()
    {
        currentStop = null;
    }

    public override Vector3 GetDrawPosition()
    {
        // TODO Offset slightly from settlement center
        return currentStop is { Destroyed: false } and not Airship ? currentStop.DrawPos : airship.TileCenter;
    }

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
