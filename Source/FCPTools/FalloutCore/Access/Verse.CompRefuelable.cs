using System.Reflection;
using HarmonyLib;

namespace FCP.Core.Access;

[StaticConstructorOnStartup]
internal static class AccessExtensions_CompRefuelable
{
    private static readonly MethodInfo m_ConsumptionRatePerTick_Get =
        AccessTools.PropertyGetter(typeof(CompRefuelable), "ConsumptionRatePerTick");

    private static readonly Func<CompRefuelable, float> ConsumptionRatePerTick_Getter =
        AccessTools.MethodDelegate<Func<CompRefuelable, float>>(m_ConsumptionRatePerTick_Get);

    static AccessExtensions_CompRefuelable()
    {
    }

    extension(CompRefuelable comp)
    {
        internal float P_ConsumptionRatePerTick => ConsumptionRatePerTick_Getter(comp);
    }
}