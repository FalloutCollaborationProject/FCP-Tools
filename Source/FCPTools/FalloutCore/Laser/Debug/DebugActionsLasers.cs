using LudeonTK;
using RimWorld.Planet;

namespace FCP.Core.Laser;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public static class DebugActionsLasers
{
    [DebugAction("FCP: Lasers", "Spawn laser shader shooters", actionType = DebugActionType.ToolMap,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void SpawnShooters()
    {
        Map map = Find.CurrentMap;
        var weapons = DefDatabase<ThingDef>.AllDefsListForReading
            .Where(d => d.equipmentType == EquipmentType.Primary &&
                        d.Verbs.Any(v => LaserProjectile.UsesBeamShader(v.defaultProjectile)))
            .OrderBy(d => d.defName, StringComparer.Ordinal).ToList();
        if (weapons.Count == 0)
        {
            Messages.Message("No laser shader weapons are loaded.", MessageTypeDefOf.RejectInput, false);
            return;
        }

        var cells = GenRadial.RadialCellsAround(UI.MouseCell(), 12f, true)
            .Where(c => c.InBounds(map) && !c.Fogged(map) && c.Standable(map) &&
                        c.GetFirstPawn(map) == null && !c.ContainsStaticFire(map))
            .Take(weapons.Count).ToList();
        if (cells.Count < weapons.Count)
        {
            Messages.Message($"Choose an open area with room for {weapons.Count} shooters.", MessageTypeDefOf.RejectInput, false);
            return;
        }

        int spawned = 0;
        foreach (ThingDef def in weapons)
        {
            var weapon = (ThingWithComps)ThingMaker.MakeThing(def, GenStuff.DefaultStuffFor(def));
            bool CanShoot(Pawn p) => p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation) &&
                !p.skills.GetSkill(SkillDefOf.Shooting).TotallyDisabled && EquipmentUtility.CanEquip(weapon, p);

            Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Colonist,
                Faction.OfPlayer, tile: map.Tile, forceGenerateNewPawn: true, canGeneratePawnRelations: false,
                mustBeCapableOfViolence: true, prohibitedTraits: [TraitDefOf.Brawler], dontGiveWeapon: true,
                validatorPostGear: CanShoot));
            if (pawn == null || !CanShoot(pawn))
            {
                if (pawn != null)
                    Find.WorldPawns.PassToWorld(pawn, PawnDiscardDecideMode.Discard);
                weapon.Destroy();
                Messages.Message($"Could not generate a shooter for {def.LabelCap}.", MessageTypeDefOf.RejectInput, false);
                continue;
            }

            pawn.equipment.AddEquipment(weapon);
            GenSpawn.Spawn(pawn, cells[spawned++], map);
            pawn.drafter.Drafted = true;
        }
    }
}
