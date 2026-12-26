using UnityEngine;

namespace FCP.Core.Laser;

[UsedImplicitly(ImplicitUseKindFlags.Assign, ImplicitUseTargetFlags.WithMembers)]
public class LaserProperties : DefModExtension
{
    public float beamWidth;
    public float beamWidthDrawScale = 1f;
    public float beamLength = -1f;
    public int damageTickRate;
    public int lifetimeTicks;
    public float sweepRatePerTick;
    public float maxSweepAngle;
    public bool damageThingsAcrossBeamLine;
    public bool debugCells;
    public bool lockOnTarget;
    public DamageDef explosionOnEnd;
    public float explosionSpeed;
    public FleckDef groundFleckDef;
    public EffecterDef endEffecterDef;
    public Vector2 textureScrollOffsetPerTick;
    public float explosionRadius;
    public SoundDef sustainerSoundDef;
    public int sustainerTickPeriod;
    public SoundDef trailSoundDef;
}