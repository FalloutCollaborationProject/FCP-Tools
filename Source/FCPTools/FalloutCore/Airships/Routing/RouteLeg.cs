using RimWorld.Planet;

namespace FCP.Core;

public class RouteLeg : IExposable
{
    private WorldObject fromObject;
    private WorldObject toObject;

    [CanBeNull]
    public WorldObject Origin => fromObject;
    [CanBeNull]
    public WorldObject Destination => toObject;

    private PlanetTile departureTile = PlanetTile.Invalid;
    public PlanetTile FromTile => departureTile.Valid ? departureTile : fromObject?.Tile ?? PlanetTile.Invalid;
    public PlanetTile ToTile => toObject.Tile;

    public RouteLeg() { } // For loading

    public RouteLeg(WorldObject from, WorldObject to)
    {
        departureTile = from.Tile;
        fromObject = from;
        toObject = to;
    }

    public void ExposeData()
    {
        Scribe_Values.Look(ref departureTile, "departureTile", PlanetTile.Invalid);
        Scribe_References.Look(ref fromObject, "from");
        Scribe_References.Look(ref toObject, "to");
    }
}
