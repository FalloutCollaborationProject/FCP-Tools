using FCP.Factions;
using LudeonTK;
using RimWorld.Planet;

namespace FCP.Core;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public static class AirshipDebugActions
{
    private const string CategoryName = "FCP: Airships";

    private static bool TrySpawnBoSAirship(int requiredStops, out Airship airship, out List<WorldObject> settlements)
    {
        airship = null;
        settlements = [];
        var group = DefDatabase<FactionGroupDef>.GetNamedSilentFail("FCP_Factions_BoS");
        Faction faction = group?.leadingFaction == null
            ? null
            : Find.FactionManager.FirstFactionOfDef(group.leadingFaction);
        if (faction == null || group.factions == null)
        {
            Messages.Message("No Brotherhood of Steel faction is available.", MessageTypeDefOf.RejectInput, false);
            return false;
        }

        settlements = Find.WorldObjects.Settlements
            .Where(s => s.Faction != null && group.factions.Contains(s.Faction.def)
                        && AirshipRoute.ValidDestination(s, s.Tile) && s.Tile.Layer == Find.WorldGrid.Surface)
            .TakeRandomDistinct(4)
            .Cast<WorldObject>()
            .ToList();

        if (settlements.Count < requiredStops)
        {
            Messages.Message($"Brotherhood surface settlements required: {requiredStops}. Found: {settlements.Count}.",
                MessageTypeDefOf.RejectInput, false);
            return false;
        }

        airship = (Airship)WorldObjectMaker.MakeWorldObject(FCPAirshipDefOf.FCP_BOS_Airship);
        airship.SetFaction(faction);
        airship.Tile = settlements.First().Tile;
        Find.WorldObjects.Add(airship);

        return true;
    }

    [DebugAction(CategoryName, "Spawn Airship (Idle)", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.Playing)]
    private static void SpawnAirshipIdle()
    {
        if (!TrySpawnBoSAirship(1, out var airship, out var settlements))
            return;

        NotifySpawned(airship, $"Airship spawned idle at {settlements[0].Label}", letter: false);
    }

    [DebugAction(CategoryName, "Spawn Airship (Route)", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.Playing)]
    private static List<DebugActionNode> SpawnAirshipWithRoute() =>
    [
        RouteAction("Patrol", stops => new PatrolRoute(stops)),
        RouteAction("Trade", stops => new TradeRoute(stops[^1])),
        RouteAction("Direct", _ => new DirectRoute())
    ];

    private static DebugActionNode RouteAction(string name, Func<List<WorldObject>, AirshipRoute> createRoute)
        => new($"{name} Route", DebugActionType.Action)
        {
            action = () =>
            {
                if (!TrySpawnBoSAirship(2, out var airship, out var stops))
                    return;

                AirshipRoute route = createRoute(stops);
                for (int i = 1; i < stops.Count; i++)
                    route.AddLeg(stops[i - 1], stops[i]);

                if (airship.TryAssignRoute(route))
                    NotifySpawned(airship, $"Airship spawned with {name.ToLowerInvariant()} route", letter: true);
                else
                    Messages.Message("Route assignment failed. Airship is idle.", airship, MessageTypeDefOf.RejectInput);
            }
        };

    private static void NotifySpawned(Airship airship, string message, bool letter)
    {
        FCPLog.Message(message);
        if (letter)
            Find.LetterStack.ReceiveLetter(LetterMaker.MakeLetter("Airship", message, LetterDefOf.NeutralEvent, airship));
        Messages.Message(message, airship, MessageTypeDefOf.NeutralEvent);
    }
}
