using RimWorld.Planet;

namespace FCP.Core;

/// <summary>
/// Simple A->B route. Default for general use.
/// </summary>
public class DirectRoute : AirshipRoute
{
    public override string DisplayLabel => "FCP_Airship_Direct".Translate();

    public override int GetDwellTicks(WorldObject stop) => GenDate.TicksPerHour * 5;
}
