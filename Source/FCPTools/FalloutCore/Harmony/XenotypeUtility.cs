namespace FCP.Core;

public static class XenotypeUtility
{
    public static bool CanUseByXenotype(this Def def, XenotypeDef xenotype)
    {
        if (def is ThingDef thingDef && xenotype?.GetModExtension<XenotypeGearExtension>() is { } gear)
        {
            if (thingDef.IsApparel && gear.allowedApparel != null)
                return gear.allowedApparel.Contains(thingDef);
            if (thingDef.IsWeapon && gear.allowedWeapons != null)
                return gear.allowedWeapons.Contains(thingDef);
        }
        var extension = def.GetModExtension<XenotypeExtension>();
        if (extension == null)
        {
            return true;
        }
        if (extension.whitelistedXenotypes != null && extension.whitelistedXenotypes.Any())
        {
            return extension.whitelistedXenotypes.Contains(xenotype);
        }
        if (extension.blacklistedXenotypes != null && extension.blacklistedXenotypes.Any())
        {
            return !extension.blacklistedXenotypes.Contains(xenotype);
        }
        return true;
    }
}