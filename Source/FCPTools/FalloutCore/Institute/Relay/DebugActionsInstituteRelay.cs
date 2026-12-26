using LudeonTK;

namespace FCP.Synths;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public static class DebugActionsInstituteRelay
{
    private const string Category = "FCP - Institute";

    [DebugAction(Category, "Play arrival", actionType = DebugActionType.ToolMap,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void Arrival() => InstituteRelayUtility.PlayArrivalEffect(UI.MouseCell(), Find.CurrentMap);

    [DebugAction(Category, "Play departure", actionType = DebugActionType.ToolMap,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void Departure() => InstituteRelayUtility.PlayDepartureEffect(UI.MouseCell(), Find.CurrentMap);

    [DebugAction(Category, "Play 10 arrivals", actionType = DebugActionType.ToolMap,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void Squad()
    {
        Map map = Find.CurrentMap;
        foreach (IntVec3 cell in GenRadial.RadialCellsAround(UI.MouseCell(), 5f, true)
                     .Where(c => c.InBounds(map)).InRandomOrder().Take(10))
        {
            InstituteRelayUtility.PlayArrivalEffect(cell, map);
        }
    }
}
