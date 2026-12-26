using HarmonyLib;
using Verse;

namespace FCP.Core
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.DescriptionFlavor), MethodType.Getter)]
    public static class Patch_CharacterDescriptionFlavor
    {
        public static void Postfix(Pawn __instance, ref string __result)
        {
            CharacterDef def = __instance.CharacterDefinition;
            if (def != null && !def.description.NullOrEmpty())
                __result = def.description;
        }
    }
}
