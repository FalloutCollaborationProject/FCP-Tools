using HarmonyLib;
using RimWorld.Planet;

namespace FCP.Core;

[HarmonyPatch]
public static class TemperatureApparelPreferencePatches
{
    private sealed class GenerationContext
    {
        public HashSet<ThingDef> avoided = new HashSet<ThingDef>();
        public HashSet<ThingDef> forced = new HashSet<ThingDef>();
        public HashSet<ThingDef> incompatible = new HashSet<ThingDef>();
    }

    [ThreadStatic] private static GenerationContext tlsContext;

    private const float ForcedCommonalityMultiplier = 10000f;

    private static List<ThingDef> prefApparelDefs;

    private static readonly Dictionary<(BodyDef, ThingDef), List<ThingDef>> incompatibleCache =
        new Dictionary<(BodyDef, ThingDef), List<ThingDef>>();

    private static List<ThingDef> PrefApparelDefs => prefApparelDefs ??= DefDatabase<ThingDef>.AllDefsListForReading
        .Where(d => d.IsApparel && d.GetCompProperties<CompProperties_TemperatureApparelPreference>() is { enabled: true })
        .ToList();

    [HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
    [HarmonyPatch(typeof(PawnApparelGenerator), nameof(PawnApparelGenerator.GenerateStartingApparelFor))]
    public static class Patch_PawnApparelGenerator_GenerateStartingApparelFor
    {
        [HarmonyPrefix]
        public static void Prefix(Pawn pawn, PawnGenerationRequest request, out bool __state)
        {
            __state = false;
            if (tlsContext != null || pawn?.RaceProps == null || !pawn.RaceProps.Humanlike || pawn.apparel == null)
                return;
            if (request.Context == PawnGenerationContext.PlayerStarter || pawn.kindDef?.apparelTags.NullOrEmpty() != false)
                return;

            float tempC = TemperatureAt(request.Tile);
            if (float.IsNaN(tempC))
                return;

            GenerationContext ctx = BuildContext(pawn, tempC);
            if (ctx == null)
                return;

            tlsContext = ctx;
            __state = true;
        }

        [HarmonyFinalizer]
        public static void Finalizer(bool __state)
        {
            if (__state)
                tlsContext = null;
        }
    }

    [HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
    [HarmonyPatch(typeof(PawnApparelGenerator), "CanUsePair")]
    public static class Patch_PawnApparelGenerator_CanUsePair
    {
        [HarmonyPrefix]
        public static bool Prefix(ThingStuffPair pair, ref bool __result)
        {
            GenerationContext ctx = tlsContext;
            if (ctx == null || pair.thing == null)
                return true;

            if (ctx.avoided.Contains(pair.thing) || ctx.incompatible.Contains(pair.thing))
            {
                __result = false;
                return false;
            }

            return true;
        }
    }

    [HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
    [HarmonyPatch(typeof(ThingStuffPair), "get_Commonality")]
    public static class Patch_ThingStuffPair_Commonality
    {
        [HarmonyPostfix]
        public static void Postfix(ThingStuffPair __instance, ref float __result)
        {
            GenerationContext ctx = tlsContext;
            if (ctx == null || __result <= 0f || __instance.thing == null)
                return;

            if (ctx.avoided.Contains(__instance.thing) || ctx.incompatible.Contains(__instance.thing))
                __result = 0f;
            else if (ctx.forced.Contains(__instance.thing))
                __result *= ForcedCommonalityMultiplier;
        }
    }

    private static float TemperatureAt(PlanetTile tile)
    {
        if (!tile.Valid)
            tile = Find.AnyPlayerHomeMap?.Tile ?? PlanetTile.Invalid;
        if (!tile.Valid || Find.World == null)
            return float.NaN;

        Map map = Current.Game.FindMap(tile);
        return map != null ? map.mapTemperature.OutdoorTemp : Find.World.tileTemperatures.GetOutdoorTemp(tile);
    }

    private static bool KindUses(PawnKindDef kind, ThingDef def)
    {
        return def.apparel.tags != null && kind.apparelTags.Any(def.apparel.tags.Contains);
    }

    private static GenerationContext BuildContext(Pawn pawn, float tempC)
    {
        PawnKindDef kind = pawn.kindDef;
        GenerationContext ctx = null;

        foreach (ThingDef def in PrefApparelDefs)
        {
            if (!KindUses(kind, def) || !def.apparel.PawnCanWear(pawn))
                continue;

            var p = def.GetCompProperties<CompProperties_TemperatureApparelPreference>();
            if (tempC > p.avoidAboveTempC || tempC < p.avoidBelowTempC)
                (ctx ??= new GenerationContext()).avoided.Add(def);
            else if (tempC < p.forceBelowTempC || tempC > p.forceAboveTempC)
                (ctx ??= new GenerationContext()).forced.Add(def);
        }

        if (ctx == null)
            return null;

        BodyDef body = pawn.RaceProps.body;
        foreach (ThingDef f in ctx.forced)
        {
            foreach (ThingDef cand in IncompatibleWith(body, f))
            {
                if (!ctx.forced.Contains(cand) && !(kind.apparelRequired?.Contains(cand) ?? false))
                    ctx.incompatible.Add(cand);
            }
        }

        return ctx;
    }

    private static List<ThingDef> IncompatibleWith(BodyDef body, ThingDef def)
    {
        if (incompatibleCache.TryGetValue((body, def), out var list))
            return list;

        list = DefDatabase<ThingDef>.AllDefsListForReading
            .Where(d => d.IsApparel && d != def && !ApparelUtility.CanWearTogether(def, d, body))
            .ToList();
        incompatibleCache[(body, def)] = list;
        return list;
    }
}
