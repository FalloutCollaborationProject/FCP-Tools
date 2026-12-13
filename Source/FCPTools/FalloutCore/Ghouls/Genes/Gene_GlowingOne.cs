namespace FCP.Core.Ghouls;

public class Gene_Ghoul_GlowingOne : Gene
{
    private int tickCounter;
    private int lastDischargeTick = -1;
    private const int RadiationTickInterval = 600;
    internal const float RadiationRadius = 3f;
    private const float ToxicBuildupAmount = 0.025f;
    private const float HealAmount = 3f;

    internal float CycleProgress => (float)tickCounter / RadiationTickInterval;
    internal int DischargeAge => lastDischargeTick < 0 ? -1 : Find.TickManager.TicksGame - lastDischargeTick;

    public override void PostAdd()
    {
        base.PostAdd();

        if (!pawn.health.hediffSet.HasHediff(HediffDefOf_Ghoul.ToxicHealing))
        {
            pawn.health.AddHediff(HediffDefOf_Ghoul.ToxicHealing);
        }
    }

    public override void PostRemove()
    {
        base.PostRemove();

        Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf_Ghoul.ToxicHealing);
        if (hediff != null)
        {
            pawn.health.RemoveHediff(hediff);
        }
    }

    public override void Tick()
    {
        base.Tick();

        if (!pawn.Spawned || pawn.Dead)
            return;

        tickCounter++;
        if (tickCounter >= RadiationTickInterval)
        {
            tickCounter = 0;
            lastDischargeTick = Find.TickManager.TicksGame;
            EmitRadiation();
        }
    }

    private void EmitRadiation()
    {
        if (pawn.Map == null)
            return;

        foreach (Thing thing in GenRadial.RadialDistinctThingsAround(pawn.Position, pawn.Map, RadiationRadius, true))
        {
            Pawn target = thing as Pawn;
            if (target == null || target == pawn || target.Dead)
                continue;

            bool isGhoul = target.genes?.GetFirstGeneOfType<Gene_GhoulBody>() != null;
            bool isGlowingOne = target.genes?.GetFirstGeneOfType<Gene_Ghoul_GlowingOne>() != null;

            if (isGhoul || isGlowingOne)
            {
                Hediff_Injury injury = target.health.hediffSet.hediffs.OfType<Hediff_Injury>().FirstOrDefault(h => h.CanHealNaturally());
                if (injury != null)
                    injury.Heal(HealAmount);
            }
            else if (target.RaceProps.IsFlesh)
            {
                Hediff toxicBuildup = target.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.ToxicBuildup);
                if (toxicBuildup != null)
                {
                    toxicBuildup.Severity += ToxicBuildupAmount;
                }
                else
                {
                    toxicBuildup = target.health.AddHediff(HediffDefOf.ToxicBuildup);
                    toxicBuildup.Severity = ToxicBuildupAmount;
                }
            }
        }
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref tickCounter, "tickCounter", 0);
        Scribe_Values.Look(ref lastDischargeTick, "lastDischargeTick", -1);
    }
}