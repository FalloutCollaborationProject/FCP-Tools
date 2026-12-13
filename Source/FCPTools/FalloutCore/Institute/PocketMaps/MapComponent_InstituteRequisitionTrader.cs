namespace FCP.Synths;

public class MapComponent_InstituteRequisitionTrader : MapComponent
{
    public MapComponent_InstituteRequisitionTrader(Map map) : base(map)
    {
    }

    public override void FinalizeInit()
    {
        base.FinalizeInit();

        PawnKindDef officerKind = SynthDefOf.FCP_Pawnkind_Institute_RequisitionOfficer;
        TraderKindDef traderKind = SynthDefOf.FCP_TraderKind_Institute_Requisition;
        if (officerKind == null || traderKind == null) return;

        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
        {
            if (pawn.kindDef != officerKind || pawn.Dead || pawn.mindState == null) continue;
            
            pawn.mindState.wantsToTradeWithColony = true;
            PawnComponentsUtility.AddAndRemoveDynamicComponents(pawn, true);
            if (pawn.trader == null)
            {
                FCPLog.Warning($"Institute requisition officer {pawn} has no trader tracker after init; skipping.");
                continue;
            }
            pawn.trader.traderKind = traderKind;
        }
    }
}
