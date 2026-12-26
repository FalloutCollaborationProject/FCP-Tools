using FCP.Core;

namespace FCP.Synths;

public static class InstituteRelayUtility
{
    public static void PlayArrivalEffect(IntVec3 cell, Map map, float scale = 1f)
        => FCPDefOf.FCP_InstituteRelayArrival.SpawnMaintained(cell, map, scale);

    public static void PlayDepartureEffect(IntVec3 cell, Map map, float scale = 1f)
        => FCPDefOf.FCP_InstituteRelayDeparture.SpawnMaintained(cell, map, scale);
}
