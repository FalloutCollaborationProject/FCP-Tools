using UnityEngine;

namespace FCP.Core;

public class DamageWorker_AddExposure : DamageWorker
{
    public override DamageResult Apply(DamageInfo dinfo, Thing thing)
    {
        if (thing is Pawn pawn && !pawn.Dead && def.additionalHediffs != null)
        {
            foreach (DamageDefAdditionalHediff extra in def.additionalHediffs)
            {
                float severity = dinfo.Amount * extra.severityPerDamageDealt;
                if (extra.victimSeverityScaling != null)
                    severity *= extra.inverseStatScaling ? Mathf.Max(0f, 1f - pawn.GetStatValue(extra.victimSeverityScaling)) : pawn.GetStatValue(extra.victimSeverityScaling);
                if (severity > 0f)
                    HealthUtility.AdjustSeverity(pawn, extra.hediff, severity);
            }
        }
        return new DamageResult();
    }
}
