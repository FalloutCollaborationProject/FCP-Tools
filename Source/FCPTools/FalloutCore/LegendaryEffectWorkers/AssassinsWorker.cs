namespace FCP.Core.LegendaryEffectWorkers;

public class AssassinsWorker : LegendaryEffectWorker
{
    public override void Notify_ApplyToPawn(ref DamageInfo damageInfo, Pawn pawn)
    {
        if (pawn != null && pawn.def == ThingDefOf.Human)
            damageInfo.SetAmount(damageInfo.Amount * 1.5f);
    }
}
