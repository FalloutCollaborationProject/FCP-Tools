namespace FCP.Core;

[StaticConstructorOnStartup]
public static class TradeTagMirror
{
    private static readonly string[] ApparelTags = ["FCP_Wastelander_Apparel", "FCP_Pre_War_Apparel", "FCP_Combat_Armors"];

    static TradeTagMirror()
    {
        foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
        {
            if (def.IsRangedWeapon && def.modContentPack != null)
            {
                if (def.modContentPack.PackageId == "rick.fcp.ballisticweapons")
                    AddTag(def, "FCP_Ballistic_Weapon");
                else if (def.modContentPack.PackageId == "rick.fcp.energyweapons")
                    AddTag(def, "FCP_Energy_Weapon");
            }
            else if (def.IsApparel && def.apparel.tags != null)
            {
                foreach (string tag in ApparelTags)
                {
                    if (def.apparel.tags.Contains(tag))
                        AddTag(def, tag);
                }
            }
        }
    }

    private static void AddTag(ThingDef def, string tag)
    {
        def.tradeTags ??= [];
        if (!def.tradeTags.Contains(tag))
            def.tradeTags.Add(tag);
    }
}
