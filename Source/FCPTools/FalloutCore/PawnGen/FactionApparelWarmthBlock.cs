namespace FCP.Core;

[StaticConstructorOnStartup]
public static class FactionApparelWarmthBlock
{
    static FactionApparelWarmthBlock()
    {
        foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
        {
            if (!def.IsApparel || def.modContentPack == null || !def.modContentPack.PackageId.StartsWith("rick.fcp."))
                continue;

            if (def.apparel.tags != null && def.apparel.tags.Any(t => t.StartsWith("FCP_")))
                def.apparel.canBeGeneratedToSatisfyWarmth = false;
        }
    }
}
