namespace FCP.Core.Ghouls;

public class Gene_Ghoul_GlowingOne : Gene, IGhoulGene
{
    private int tickCounter;
    private int lastDischargeTick = -1;
    private const int RadiationTickInterval = 600;
    internal const float RadiationRadius = 3f;
    private const float ToxicBuildupAmount = 0.025f;
    private const float HealAmount = 3f;

    private static readonly int RadiationCellCount = GenRadial.NumCellsInRadius(RadiationRadius);

    internal float CycleProgress => (float)tickCounter / RadiationTickInterval;
    internal int DischargeAge => lastDischargeTick < 0 ? -1 : Find.TickManager.TicksGame - lastDischargeTick;

    public override void PostAdd()
    {
        base.PostAdd();
        tickCounter = Math.Abs(pawn.HashOffset() % RadiationTickInterval);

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
        Map map = pawn.Map;
        if (map == null)
            return;

        IntVec3 center = pawn.Position;
        HashSet<Pawn> multiCellPawns = null;
        try
        {
            for (int i = 0; i < RadiationCellCount; i++)
            {
                IntVec3 cell = center + GenRadial.RadialPattern[i];
                if (!cell.InBounds(map))
                    continue;

                var things = cell.GetThingList(map);
                for (int j = 0; j < things.Count; j++)
                {
                    if (things[j] is not Pawn target || target == pawn || target.Dead)
                        continue;

                    if (target.def.size.x > 1 || target.def.size.z > 1)
                    {
                        multiCellPawns ??= SimplePool<HashSet<Pawn>>.Get();
                        if (!multiCellPawns.Add(target))
                            continue;
                    }

                    ApplyRadiation(target);
                }
            }
        }
        finally
        {
            if (multiCellPawns != null)
            {
                multiCellPawns.Clear();
                SimplePool<HashSet<Pawn>>.Return(multiCellPawns);
            }
        }
    }

    private static void ApplyRadiation(Pawn target)
    {
        if (target.IsGhoul())
        {
            var hediffs = target.health.hediffSet.hediffs;
            for (int i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i] is Hediff_Injury injury && injury.CanHealNaturally())
                {
                    injury.Heal(HealAmount);
                    break;
                }
            }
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

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref tickCounter, "tickCounter", 0);
        Scribe_Values.Look(ref lastDischargeTick, "lastDischargeTick", -1);
    }
}