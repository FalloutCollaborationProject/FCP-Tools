using System.Text;
using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

[UsedImplicitly]
public partial class Airship : WorldObject
{
    private AirshipState currentState;
    private AirshipRoute route;
    private AirshipTweener tweener;

    [CanBeNull]
    public AirshipRoute Route => route;
    public bool IsIdle => currentState is IdleState or null;
    internal Vector3 TileCenter => Tile.Valid && Find.WorldGrid.InBounds(Tile) ? Find.WorldGrid.GetTileCenter(Tile) : Vector3.zero;
    public Vector3 TargetDrawPos => currentState?.DrawPosition ?? TileCenter;
    [CanBeNull]
    internal WorldObject Dock => currentState?.Dock;

    public override Vector3 DrawPos => Dock is { } dock && WorldRendererUtility.WorldSelected
        ? AirshipDockLayout.Position(this, dock)
        : tweener?.TweenedPos ?? TargetDrawPos;

    public override string GetInspectString()
    {
        var builder = new StringBuilder();
        string inherited = base.GetInspectString();
        if (!string.IsNullOrWhiteSpace(inherited))
            builder.AppendLine(inherited.TrimEnd());

        if (currentState == null)
            builder.AppendLine("FCP_Airship_Idle".Translate());
        else
            currentState.AppendInspectString(builder);

        if (Verse.DebugSettings.godMode)
        {
            builder.AppendLine($"[DEV] State: {currentState?.GetType().Name ?? "None"}");
            string loop = route?.ShouldLoop == true ? " (looping)" : "";
            builder.AppendLine($"[DEV] Route: {route?.GetType().Name ?? "None"}{loop}");
            builder.AppendLine($"[DEV] Queued legs: {route?.RemainingLegs.Count ?? 0}");
            currentState?.AppendDebugInspectString(builder);
        }

        return builder.ToString().TrimEnd();
    }

    internal void Arrive()
    {
        if (currentState is TravellingState && ValidateJourney())
            TransitionToState(new AtStopState(this));
    }

    private bool ValidateJourney()
    {
        if (currentState is not TravellingState travel)
            return true;

        if (AirshipRoute.ValidDestination(route?.CurrentLeg?.Destination, Tile))
            return true;

        if (route is { ShouldLoop: true } && !route.EnsureDestination(Tile))
            route.OnRouteComplete(this);

        if (route?.EnsureDestination(Tile) == true)
            travel.Redirect(travel.DrawPosition);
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
    public bool TryAssignRoute(AirshipRoute newRoute)
    {
        if (!IsIdle || newRoute == null || !newRoute.CanStart(Tile) || !newRoute.TryStart())
            return false;

        route = newRoute;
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
        Find.Airships?.Register(this);
    }

    public override void PostRemove()
    {
        base.PostRemove();
        Find.Airships?.Deregister(this);
    }

    protected override void TickInterval(int delta)
    {
        base.TickInterval(delta);
        // The first tick after loading runs with world object references resolved.
        if (currentState is AtStopState && route == null)
            CancelRoute();
        else if (ValidateJourney())
            currentState?.Tick(delta);
        tweener?.Tick(delta);
    }

    [CanBeNull]
    private WorldObject SelectionTarget
    {
        get
        {
            if (currentState is not TravellingState)
                return Dock is { Spawned: true, SelectableNow: true } dock ? dock : null;

            var destination = route?.CurrentLeg?.Destination;
            return AirshipRoute.ValidDestination(destination, Tile) && destination.SelectableNow ? destination : null;
        }
    }

    public override IEnumerable<Gizmo> GetGizmos()
    {
        foreach (Gizmo gizmo in base.GetGizmos())
            yield return gizmo;

        if (SelectionTarget is { } target)
        {
            yield return new Command_Action
            {
                defaultLabel = "FCP_Airship_SelectTarget".Translate(target.LabelCap),
                defaultDesc = currentState is TravellingState
                    ? "FCP_Airship_SelectDestinationDesc".Translate(target.LabelCap)
                    : "FCP_Airship_SelectDockDesc".Translate(target.LabelCap),
                icon = target.ExpandingIcon,
                defaultIconColor = target.ExpandingIconColor,
                groupKey = target.ID,
                action = () =>
                {
                    if (SelectionTarget != target)
                        return;

                    Find.WorldSelector.ClearSelection();
                    Find.WorldSelector.Select(target);
                }
            };
        }

        if (Verse.DebugSettings.godMode)
            foreach (Gizmo gizmo in GetDebugGizmos())
                yield return gizmo;
    }

    public override void DrawExtraSelectionOverlays()
    {
        base.DrawExtraSelectionOverlays();

        if (Dock is { Spawned: true } dock)
        {
            Vector3 from = DrawPos;
            Vector3 to = dock.DrawPos;
            // Lift the line above the globe just like the route overlay.
            GenDraw.DrawWorldLineBetween(from + from.normalized * 0.08f, to + to.normalized * 0.08f, 0.5f);
        }

        if (route != null)
            AirshipRouteDrawer.Draw(route, DrawPos, Tile);
    }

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

        if (!route.HasActiveLeg && !route.TryStart())
            return false;
        if (IsIdle)
            TransitionToState(new TravellingState(this));
        return true;
    }

    public override void ExposeData()
    {
        base.ExposeData();

        Scribe_Deep.Look(ref route, "route");
        Scribe_Deep.Look(ref currentState, "state");

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            currentState?.PostLoadInit(this);
        }
    }
}
