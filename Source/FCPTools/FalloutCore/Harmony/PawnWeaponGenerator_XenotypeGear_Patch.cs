using HarmonyLib;

namespace FCP.Core;

[HarmonyPatchCategory(FCPCoreMod.LatePatchesCategory)]
[HarmonyPatch(typeof(PawnWeaponGenerator), nameof(PawnWeaponGenerator.TryGenerateWeaponFor))]
public static class PawnWeaponGenerator_XenotypeGear_Patch
{
    public static bool Prefix(Pawn pawn, PawnGenerationRequest request)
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
        if (weapon.TryGetComp<CompEquippable>() != null)
        {
            if (pawn.kindDef.weaponStyleDef != null)
                weapon.StyleDef = pawn.kindDef.weaponStyleDef;
            else if (pawn.Ideo != null)
                weapon.StyleDef = pawn.Ideo.GetStyleFor(weapon.def);
        }

        float biocodeChance = request.BiocodeWeaponChance > 0f ? request.BiocodeWeaponChance : pawn.kindDef.biocodeWeaponChance;
        if (Rand.Value < biocodeChance)
            weapon.TryGetComp<CompBiocodable>()?.CodeFor(pawn);

        pawn.equipment.AddEquipment(weapon);
        return false;
    }
}
