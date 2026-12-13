namespace FCP.Railroad;

public static class SynthDetectionUtility
{
    public static IEnumerable<Pawn> GetHiddenSynthColonists(Map map)
    {
        if (RailroadDefOf.FCP_Hediff_SynthComponents_GenIII == null)
            yield break;

        foreach (Pawn pawn in map.mapPawns.FreeColonists)
        {
            Hediff components = pawn.health.hediffSet.GetFirstHediffOfDef(RailroadDefOf.FCP_Hediff_SynthComponents_GenIII);
            if (components != null && !components.Visible)
                yield return pawn;
        }
    }
}
