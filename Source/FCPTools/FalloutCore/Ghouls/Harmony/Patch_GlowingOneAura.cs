using HarmonyLib;
using UnityEngine;

namespace FCP.Core.Ghouls;

// This runs after both cached and uncached map draws, before the renderer clears its results.
[StaticConstructorOnStartup]
[HarmonyPatch(typeof(PawnRenderer), "SetSilhouetteData")]
internal static class Patch_GlowingOneAura
{
    private static readonly MaterialPropertyBlock Properties = new();
    private static readonly Lazy<Material> Aura = new(CreateMaterial);

    private static Material CreateMaterial()
    {
        try
        {
            var def = FCPDefOf.FCP_GlowingOneAura;
            Shader shader = def != null && DefDatabase<ShaderDef>.GetNamedSilentFail(def.shaderPath) != null
                ? def.Shader : null;
            if (shader != null)
                return new Material(shader);
            FCPLog.Warning("Could not load FCP_GlowingOneAura shader.");
        }
        catch (Exception e)
        {
            FCPLog.Warning($"Could not initialize Glowing One aura: {e}");
        }
        return null;
    }

    private static void Postfix(Pawn ___pawn, Vector3 pos)
    {
        if (!___pawn.Spawned || ___pawn.Dead || ___pawn.Map != Find.CurrentMap ||
            ___pawn.genes?.GetFirstGeneOfType<Gene_Ghoul_GlowingOne>() is not { Active: true } gene ||
            ___pawn.IsPsychologicallyInvisible() || ___pawn.Position.Fogged(___pawn.Map) || Aura.Value == null)
            return;

        int age = gene.DischargeAge;
        const float radius = Gene_Ghoul_GlowingOne.RadiationRadius;
        float extent = age is >= 0 and < 60 ? radius * 1.4f : 2.8f;
        var matrix = Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(2 * extent, 1f, 2 * extent));
        Properties.SetVector("_Aura", new Vector4(Find.TickManager.TicksGame % 3600 / 60f, gene.CycleProgress, age, radius));
        Properties.SetFloat("_Extent", extent);
        Graphics.DrawMesh(MeshPool.plane10, matrix, Aura.Value, 0, null, 0, Properties);
    }
}
