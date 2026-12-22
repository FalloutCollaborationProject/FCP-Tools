using HarmonyLib;

namespace FCP.Core;

[HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
[HarmonyPatch(typeof(PawnWeaponGenerator), nameof(PawnWeaponGenerator.TryGenerateWeaponFor))]
public static class PawnWeaponGenerator_XenotypeGear_Patch
{
    public static bool Prefix(Pawn pawn)
    {
        List<ThingDef> allowed = pawn.genes?.Xenotype?.GetModExtension<XenotypeGearExtension>()?.allowedWeapons;
        if (allowed.NullOrEmpty())
            return true;

        if (pawn.kindDef.weaponTags.NullOrEmpty() || !pawn.RaceProps.ToolUser || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation) || pawn.WorkTagIsDisabled(WorkTags.Violent))
            return false;

        bool canShoot = !pawn.WorkTagIsDisabled(WorkTags.Shooting);
        if (!allowed.Where(d => (canShoot || !d.IsRangedWeapon) && !d.IsUniqueItemAndCreatedAlready()).TryRandomElement(out ThingDef def))
            return false;

        pawn.equipment.DestroyAllEquipment();
        ThingWithComps weapon = (ThingWithComps)ThingMaker.MakeThing(def, GenStuff.RandomStuffByCommonalityFor(def));
        PawnGenerator.PostProcessGeneratedGear(weapon, pawn);
        pawn.equipment.AddEquipment(weapon);
        return false;
    }
}
