using RimWorld;
using Verse.AI.Group;

namespace FCP.Core.Hediffs;

public class HediffCompProperties_ForceHostileFaction : HediffCompProperties
{
    public FactionDef factionDef;

    public HediffCompProperties_ForceHostileFaction() =>
        compClass = typeof(HediffComp_ForceHostileFaction);
}

public class HediffComp_ForceHostileFaction : HediffComp
{
    public HediffCompProperties_ForceHostileFaction Props =>
        (HediffCompProperties_ForceHostileFaction)props;

    public override void CompPostPostAdd(DamageInfo? dinfo)
    {
        base.CompPostPostAdd(dinfo);
        EnsureHostile();
    }

    public override void Notify_Spawned()
    {
        base.Notify_Spawned();
        EnsureHostile();
    }

    public override void CompPostTick(ref float severityAdjustment)
    {
        base.CompPostTick(ref severityAdjustment);
        if (!Pawn.IsHashIntervalTick(60) || !Pawn.Spawned || Pawn.Dead || Pawn.Downed || Pawn.IsPrisoner || Pawn.Faction == null || Pawn.Faction.IsPlayer || Pawn.GetLord() != null)
            return;

        LordJob_AssaultColony lordJob = new LordJob_AssaultColony(Pawn.Faction, canKidnap: false, canTimeoutOrFlee: false);
        LordMaker.MakeNewLord(Pawn.Faction, lordJob, Pawn.Map, Gen.YieldSingle(Pawn));
    }

    private void EnsureHostile()
    {
        Faction faction = Find.FactionManager.FirstFactionOfDef(Props.factionDef) ?? Faction.OfPirates;

        if (Pawn.Faction != faction)
        {
            Pawn.SetFaction(faction);
        }
    }
}
