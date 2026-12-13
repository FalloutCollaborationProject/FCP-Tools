using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

[UsedImplicitly]
public class Airship : WorldObject
{
    private AirshipState currentState = null;
    private AirshipRoute route;
    private AirshipTweener tweener;

    public AirshipRoute Route => route;
    public bool IsIdle => currentState is IdleState or null;
    internal Vector3 TileCenter => Tile.Valid && Find.WorldGrid.InBounds(Tile) ? Find.WorldGrid.GetTileCenter(Tile) : Vector3.zero;
    public Vector3 TargetPos => currentState?.GetDrawPosition() ?? TileCenter;
    public override Vector3 DrawPos => tweener?.TweenedPos ?? TargetPos;

    internal void Arrive()
    {
        if (currentState is TravellingState && ValidateJourney())
            TransitionToState(new AtStopState(this));
    }

    private bool ValidateJourney()
    {
        if (currentState is not TravellingState travel)
            return true;

        if (AirshipRoute.ValidDestination(route?.CurrentLeg?.toObject, Tile))
            return true;

        if (route is { ShouldLoop: true } && !route.EnsureDestination(Tile))
            route.OnRouteComplete(this);

        if (route?.EnsureDestination(Tile) == true)
            travel.Redirect(travel.GetDrawPosition());
        else
            CancelRoute();
        return false;
    }

    internal void Depart()
    {
        if (currentState is not AtStopState)
            return;

        if (!route.EnsureDestination(Tile))
            route.OnRouteComplete(this);

        TransitionToState(route.EnsureDestination(Tile) ? new TravellingState(this) : new IdleState(this));
    }

    internal void CancelRoute()
    {
        route = null;
        TransitionToState(new IdleState(this));
    }

    private void TransitionToState(AirshipState newState)
    {
        currentState?.OnExit();
        currentState = newState;
        currentState.OnEnter();
    }

    /// <summary>
    /// Assign a new route to the airship and start travelling.
    /// </summary>
    public void AssignRoute(AirshipRoute newRoute) => TryAssignRoute(newRoute);

    public bool TryAssignRoute(AirshipRoute newRoute)
    {
        if (!IsIdle || newRoute == null || !newRoute.CanStart(Tile))
            return false;

        route = newRoute;
        route.StartRoute();
        TransitionToState(new TravellingState(this));
        return true;
    }

    public override void SpawnSetup()
    {
        base.SpawnSetup();
        tweener = new AirshipTweener(this);

        if (currentState == null)
            TransitionToState(new IdleState(this));

        tweener.ResetToTarget();
        WorldComponent_AirshipManager.Instance?.Register(this);
    }

    public override void PostRemove()
    {
        base.PostRemove();
        WorldComponent_AirshipManager.Instance?.Deregister(this);
    }

    protected override void TickInterval(int delta)
    {
        base.TickInterval(delta);
        // The first tick after loading runs with world object references resolved.
        if (currentState is AtStopState && route == null)
            CancelRoute();
        else if (ValidateJourney())
            currentState?.Tick(delta);
        tweener?.TweenerTickInterval(delta);
    }

    public override void DrawExtraSelectionOverlays()
    {
        base.DrawExtraSelectionOverlays();

        if (route == null) return;

        Vector3 prev = DrawPos;

        // Line to current leg destination
        if (AirshipRoute.ValidDestination(route.CurrentLeg?.toObject, Tile))
        {
            Vector3 next = Find.WorldGrid.GetTileCenter(route.CurrentLeg.ToTile);
            DrawWorldArc(prev, next);
            prev = next;
        }

        // Lines between remaining stops
        foreach (RouteLeg leg in route.RemainingLegs)
        {
            if (!AirshipRoute.ValidDestination(leg?.toObject, Tile))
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

    public void AppendDestination(WorldObject destination) => TryAppendDestination(destination);

    public bool TryAppendDestination(WorldObject destination)
    {
        if (!AirshipRoute.ValidDestination(destination, Tile))
            return false;

        if (route == null || IsIdle && !AirshipRoute.ValidDestination(route.LastStop, Tile))
        {
            var direct = new DirectRoute();
            direct.AddLeg(this, destination);
            return TryAssignRoute(direct);
        }

        if (!route.TryAppendLeg(destination))
            return false;

        if (route.CurrentLeg == null)
            route.StartRoute();
        if (IsIdle)
            TransitionToState(new TravellingState(this));
        return true;
    }

    public override IEnumerable<Gizmo> GetGizmos()
    {
        foreach (Gizmo g in base.GetGizmos())
            yield return g;

        if (!Verse.DebugSettings.godMode)
            yield break;

        // Arrive Now
        {
            var cmd = new Command_Action
            {
                defaultLabel = "Dev: Arrive Now",
                defaultDesc = "Force-complete the current travel leg immediately.",
                action = () =>
                {
                    Arrive();
                    tweener?.ResetToTarget();
                }
            };
            if (currentState is not TravellingState)
                cmd.Disable("Not currently travelling.");
            yield return cmd;
        }
        // Depart Now
        {
            var cmd = new Command_Action
            {
                defaultLabel = "Dev: Depart Now",
                defaultDesc = "Skip dwell time and immediately depart the current stop.",
                action = () =>
                {
                    Depart();
                    tweener?.ResetToTarget();
                }
            };
            if (currentState is not AtStopState)
                cmd.Disable("Not currently docked at a stop.");
            yield return cmd;
        }
        // Add Destination
        yield return new Command_Action
        {
            defaultLabel = "Dev: Add Destination",
            defaultDesc = "Click a settlement on the world map to append it to the route.",
            action = () =>
            {
                Find.WorldTargeter.BeginTargeting(
                    action: target =>
                    {
                        if (target.WorldObject is Settlement settlement)
                        {
                            return TryAppendDestination(settlement);
                        }
                        Messages.Message("Must select a settlement.", MessageTypeDefOf.RejectInput, historical: false);
                        return false;
                    },
                    canTargetTiles: false,
                    mouseAttachment: null,
                    closeWorldTabWhenFinished: false,
                    onUpdate: null,
                    extraLabelGetter: null
                );
            }
        };
        // Log State
        yield return new Command_Action
        {
            defaultLabel = "Dev: Log State",
            defaultDesc = "Print airship state info to the dev console.",
            action = () =>
            {
                string stateInfo = currentState switch
                {
                    TravellingState ts => $"Travelling ({ts.TravelProgress * 100f:F1}%)",
                    AtStopState => "AtStop",
                    IdleState => $"Idle at {route?.LastStop?.Label ?? "Unknown"}",
                    null => "No state",
                    _ => currentState.GetType().Name
                };
                int legsLeft = route?.RemainingLegs.Count() ?? 0;
                FCPLog.Message($"[Airship] State: {stateInfo} | Route: {route?.GetType().Name ?? "None"} | Legs remaining: {legsLeft}");
            }
        };
    }

    public override void ExposeData()
    {
        base.ExposeData();

        Scribe_Deep.Look(ref route, "route");
        Scribe_Deep.Look(ref currentState, "state");

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            currentState?.PostLoadInit(loadAirship: this);
        }
    }

}
