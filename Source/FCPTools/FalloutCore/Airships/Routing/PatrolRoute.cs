using RimWorld.Planet;

namespace FCP.Core;

/// <summary>
/// Looping patrol route. When complete, rebuilds the route in reverse to patrol back and forth.
/// </summary>
public class PatrolRoute : AirshipRoute
{
    private List<WorldObject> patrolStops = [];

    public PatrolRoute() { }

    public PatrolRoute(List<WorldObject> stops)
    {
        patrolStops = [.. stops];
    }

    public override string DisplayLabel => "FCP_Airship_Patrol".Translate();

    public override int GetDwellTicks(WorldObject stop) => GenDate.TicksPerHour * 3;

    public override WorldObject PreviewNextStop(PlanetTile origin)
    {
        if (base.PreviewNextStop(origin) is { } next)
            return next;

        // Mirror the turnaround without reversing the saved patrol or creating legs.
        WorldObject end = null;
        for (int i = patrolStops.Count - 1; i >= 0; i--)
        {
            WorldObject stop = patrolStops[i];
            if (!ValidDestination(stop, origin))
                continue;
            if (end != null)
                return end == LastStop && end.Tile == origin ? stop : end;
            end = stop;
        }
        return null;
    }

    public override void OnRouteComplete(Airship airship)
    {
        patrolStops.RemoveAll(stop => !ValidDestination(stop, airship.Tile));
        if (patrolStops.Count < 2)
            return;

        // Reverse the stops and rebuild legs
        patrolStops.Reverse();
        if (patrolStops[0].Tile != airship.Tile || airship.Route.LastStop != patrolStops[0])
            AddLeg(airship, patrolStops[0]);
        for (int i = 0; i < patrolStops.Count - 1; i++)
            AddLeg(patrolStops[i], patrolStops[i + 1]);

        TryStart();
    }

    public override bool ShouldLoop => true;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Collections.Look(ref patrolStops, "patrolStops", LookMode.Reference);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            patrolStops ??= [];
        }
    }
}
