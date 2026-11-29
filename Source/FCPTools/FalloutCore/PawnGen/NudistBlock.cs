namespace FCP.Core;

[StaticConstructorOnStartup]
public static class NudistBlock
{
    static NudistBlock()
    {
        foreach (PawnKindDef kind in DefDatabase<PawnKindDef>.AllDefs)
        {
            if (kind.modContentPack == null || !kind.modContentPack.PackageId.StartsWith("rick.fcp."))
                continue;

            kind.disallowedTraits ??= [];
            if (!kind.disallowedTraits.Contains(TraitDefOf.Nudist))
                kind.disallowedTraits.Add(TraitDefOf.Nudist);
        }
    }
}
