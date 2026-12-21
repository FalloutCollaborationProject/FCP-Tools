namespace FCP.Synths;

public class PawnsArrivalModeWorker_InstituteRelay : PawnsArrivalModeWorker
{
    public override bool CanUseWith(IncidentParms parms)
    {
        return parms.faction != null && parms.faction.def == SynthDefOf.FCP_Faction_Institute
            && base.CanUseWith(parms);
    }

    public override void Arrive(List<Pawn> pawns, IncidentParms parms)
    {
        var map = (Map)parms.target;

        foreach (Pawn pawn in pawns)
        {
            IntVec3 loc = CellFinder.RandomClosewalkCellNear(parms.spawnCenter, map, 6);
            InstituteRelayUtility.PlayArrivalEffect(loc, map);
            GenSpawn.Spawn(pawn, loc, map, parms.spawnRotation);
        }
    }

    public override bool TryResolveRaidSpawnCenter(IncidentParms parms)
    {
        var map = (Map)parms.target;
        parms.spawnRotation = Rot4.Random;

        if (!parms.spawnCenter.IsValid && !DropCellFinder.TryFindRaidDropCenterClose(out parms.spawnCenter, map))
        {
            parms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
            return parms.raidArrivalMode.Worker.TryResolveRaidSpawnCenter(parms);
        }

        return true;
    }
}
