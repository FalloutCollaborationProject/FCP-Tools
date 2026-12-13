using RimWorld.Planet;

namespace FCP.Core;

[PublicAPI]
public class WorldComponent_AirshipManager : WorldComponent
{
    public static WorldComponent_AirshipManager Instance { get; private set; }

    private readonly List<Airship> activeAirships = [];
    public IReadOnlyList<Airship> Airships => activeAirships;

    public WorldComponent_AirshipManager(World world) : base(world)
    {
        Instance = this;
    }

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        Instance = this;
        RebuildRegistry();
    }

    private void RebuildRegistry()
    {
        activeAirships.Clear();
        foreach (WorldObject obj in Find.WorldObjects.AllWorldObjects)
        {
            if (obj is Airship airship)
                activeAirships.Add(airship);
        }
    }

    public void Register(Airship airship)
    {
        if (!activeAirships.Contains(airship))
            activeAirships.Add(airship);
    }

    public void Deregister(Airship airship)
    {
        activeAirships.Remove(airship);
    }

    /// <summary>Returns the closest idle airship to a tile for a given faction.</summary>
    public Airship FindNearest(PlanetTile tile, Faction faction)
    {
        if (!tile.Valid || !Find.WorldGrid.InBounds(tile))
            return null;

        Airship nearest = null;
        float bestDist = float.MaxValue;

        foreach (Airship airship in activeAirships)
        {
            if (airship.Faction != faction || !airship.IsIdle || !airship.Tile.Valid
                || airship.Tile.Layer != tile.Layer || !Find.WorldGrid.InBounds(airship.Tile))
                continue;

            float dist = Find.WorldGrid.ApproxDistanceInTiles(airship.Tile, tile);
            if (dist < bestDist)
            {
                bestDist = dist;
                nearest = airship;
            }
        }

        return nearest;
    }

    /// <summary>Returns an idle airship for a given faction.</summary>
    public Airship FindAvailable(Faction faction)
    {
        foreach (Airship airship in activeAirships)
        {
            if (airship.Faction == faction && airship.IsIdle)
                return airship;
        }

        return null;
    }

    /// <summary>
    /// Find the best candidate airship and send it to a destination with a route of the given type.
    /// </summary>
    public bool RequestAirship(WorldObject destination, Faction faction, AirshipRoute route)
    {
        if (route == null || route.HasNextLeg() || destination == null || faction == null
            || !AirshipRoute.ValidDestination(destination, destination.Tile))
            return false;

        Airship airship = FindNearest(destination.Tile, faction);
        if (airship == null)
            return false;

        route.AddLeg(airship, destination);
        return airship.TryAssignRoute(route);
    }
}
