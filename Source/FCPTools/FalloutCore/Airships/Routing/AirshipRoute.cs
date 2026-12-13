using RimWorld.Planet;

namespace FCP.Core;

/// <summary>
/// Handles the travel queue/path. Subclasses define dwell times and arrival/completion behavior.
/// </summary>
public abstract class AirshipRoute : IExposable
{
    private Queue<RouteLeg> legs = new Queue<RouteLeg>();
    private RouteLeg currentLeg;
    private WorldObject lastStop;

    [CanBeNull]
    public RouteLeg CurrentLeg => currentLeg;
    [CanBeNull]
    public WorldObject LastStop => lastStop;

    public bool HasNextLeg() => currentLeg != null || legs.Count > 0;
    public IEnumerable<RouteLeg> RemainingLegs => legs;

    /// <summary>How long the airship should dwell at a given stop, in ticks.</summary>
    public abstract int GetDwellTicks(WorldObject stop);

    /// <summary>Called when the airship arrives at a stop.</summary>
    public abstract void OnArriveAtStop(Airship airship, WorldObject stop);

    /// <summary>Called when the route has no more legs.</summary>
    public abstract void OnRouteComplete(Airship airship);

    /// <summary>If true, the route loops when complete.</summary>
    public virtual bool ShouldLoop => false;

    public void AddLeg(WorldObject from, WorldObject to) => legs.Enqueue(new RouteLeg(from, to));

    [Pure, ContractAnnotation("stop:null => false")]
    internal static bool ValidDestination([CanBeNull] WorldObject stop, PlanetTile origin)
        => stop is { Destroyed: false, Spawned: true } and not Airship
           && origin.Valid && stop.Tile.Valid && stop.Tile.Layer == origin.Layer
           && Find.WorldGrid.InBounds(origin) && Find.WorldGrid.InBounds(stop.Tile);

    internal bool CanStart(PlanetTile origin)
    {
        if (currentLeg != null || legs.Count == 0)
            return false;

        foreach (RouteLeg leg in legs)
        {
            if (leg?.fromObject == null || leg.FromTile != origin || !ValidDestination(leg.toObject, origin))
                return false;
            origin = leg.ToTile;
        }
        return true;
    }

    public void AppendLeg(WorldObject to) => TryAppendLeg(to);

    internal bool TryAppendLeg(WorldObject to)
    {
        WorldObject from = legs.Count > 0 ? legs.Last()?.toObject : currentLeg?.toObject ?? lastStop;
        if (from == null || !ValidDestination(to, from.Tile))
            return false;

        AddLeg(from, to);
        return true;
    }

    internal bool EnsureDestination(PlanetTile origin)
    {
        while (!ValidDestination(currentLeg?.toObject, origin))
        {
            if (!legs.TryDequeue(out currentLeg))
                return false;
        }
        return true;
    }

    public void StartRoute()
    {
        if (legs.Count > 0)
            currentLeg = legs.Dequeue();
        else
            FCPLog.Error("AirshipRoute called StartRoute with empty legs");
    }

    public void CompleteCurrentLeg()
    {
        lastStop = currentLeg?.toObject;

        if (legs.Count > 0)
            currentLeg = legs.Dequeue();
        else
            currentLeg = null;
    }

    public virtual void ExposeData()
    {
        Scribe_Deep.Look(ref currentLeg, "currentLeg");
        Scribe_References.Look(ref lastStop, "lastSettlement");
        Scribe_Collections.Look(ref legs, "legs", LookMode.Deep);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            legs ??= new Queue<RouteLeg>();
        }
    }
}

/// <summary>
/// Individual Stop along a AirshipRoute
/// </summary>
public class RouteLeg : IExposable
{
    public WorldObject fromObject;
    public WorldObject toObject;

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
