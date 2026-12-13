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

        FCPLog.Message($"Airship spawned idle at {settlements.First().Label}");
        Messages.Message($"Airship spawned idle at {settlements.First().Label}", airship, MessageTypeDefOf.NeutralEvent);
    }

    [DebugAction(CategoryName, "Spawn Airship (Route)", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.Playing)]
    private static List<DebugActionNode> SpawnAirshipWithRoute()
    {
        return
        [
            new DebugActionNode("Patrol Route", DebugActionType.Action)
            {
                action = () =>
                {
                    if (!TrySpawnBoSAirship(2, out var airship, out var settlements))
                        return;
                    
                    var route = new PatrolRoute(settlements);
                    BuildLegs(route, settlements);
                    airship.AssignRoute(route);
                    NotifySpawned(airship, "patrol");
                }
            },
            new DebugActionNode("Trade Route", DebugActionType.Action)
            {
                action = () =>
                {
                    if (!TrySpawnBoSAirship(2, out var airship, out var settlements))
                        return;
                    
                    WorldObject tradeTarget = settlements.Last();
                    var route = new TradeRoute(tradeTarget);
                    BuildLegs(route, settlements);
                    airship.AssignRoute(route);
                    NotifySpawned(airship, "trade");
                }
            },
            new DebugActionNode("Direct Route", DebugActionType.Action)
            {
                action = () =>
                {
                    if (!TrySpawnBoSAirship(2, out var airship, out var settlements))
                        return;
                    
                    var route = new DirectRoute();
                    BuildLegs(route, settlements);
                    airship.AssignRoute(route);
                    NotifySpawned(airship, "direct");
                }
            }
        ];
    }

    private static void BuildLegs(AirshipRoute route, List<WorldObject> stops)
    {
        for (int i = 0; i < stops.Count - 1; i++)
            route.AddLeg(stops[i], stops[i + 1]);
    }

    private static void NotifySpawned(Airship airship, string routeType)
    {
        string msg = $"Airship spawned with {routeType} route";
        FCPLog.Message(msg);
        ChoiceLetter letter = LetterMaker.MakeLetter("Airship", msg, LetterDefOf.NeutralEvent, airship);
        Find.LetterStack.ReceiveLetter(letter);
        Messages.Message(msg, airship, MessageTypeDefOf.NeutralEvent);
    }
}
