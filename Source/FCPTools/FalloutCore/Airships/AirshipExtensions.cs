using Prepatcher;
using RimWorld.Planet;
using Waylith.Injection;

namespace FCP.Core;

[PublicAPI]
public static class AirshipExtensions
{
    [PrepatcherField]
    [InjectComponent]
    private static AirshipManager GetAirships(World world)
        => throw new InvalidOperationException("World.Airships was not injected.");

    extension(World world)
    {
        [NotNull]
        public AirshipManager Airships => GetAirships(world);
    }

    extension(Find)
    {
        [CanBeNull]
        public static AirshipManager Airships => Find.World?.Airships;
    }
}
