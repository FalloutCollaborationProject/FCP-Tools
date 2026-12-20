using UnityEngine;

namespace FCP.Core.Laser;

[UsedImplicitly]
public sealed class MapComponent_LaserBeamVisuals(Map map) : MapComponent(map)
{
    private readonly record struct BeamTrail(
        Vector3 Start, Vector3 End, int Launch, int Id, int Impact, float Width, bool Green);

    private readonly List<BeamTrail> trails = new List<BeamTrail>();
    private MaterialPropertyBlock properties;

    public void Remember(Vector3 start, Vector3 end, int launch, int id, float width, bool green)
        => trails.Add(new BeamTrail(start, end, launch, id, Find.TickManager.TicksGame, width, green));

    public override void MapComponentTick()
    {
        while (trails.Count > 0 && Find.TickManager.TicksGame - trails[0].Impact >= 6)
            trails.RemoveAt(0);
    }

    public override void MapComponentDraw()
    {
        if (trails.Count == 0 || LaserProjectile.BeamMaterial.Value is not { } material)
            return;

        foreach (BeamTrail trail in trails)
        {
            if (trail.End.ToIntVec3().Fogged(map))
                continue;

            Vector3 delta = (trail.End - trail.Start).Yto0();
            if (delta.sqrMagnitude <= 0f)
                continue;

            Vector3 center = (trail.Start + trail.End) * 0.5f + Vector3.up;
            DrawBeam(center, Quaternion.LookRotation(delta), delta.magnitude, material,
                trail.Launch, trail.Id, trail.Width, trail.Green, Find.TickManager.TicksGame - trail.Impact);
        }
    }

    public void DrawBeam(Vector3 pos, Quaternion rotation, float length, Material material,
        int launch, int id, float width, bool green, int impactAge = 0)
    {
        if (length <= 0f)
            return;

        var matrix = Matrix4x4.TRS(pos, rotation, new Vector3(width, 1f, length));
        float seconds = (Find.TickManager.TicksGame - launch) / 60f;
        properties ??= new MaterialPropertyBlock();
        properties.SetVector("_Beam", new Vector4(length, seconds, id % 1024, impactAge));
        properties.SetFloat("_GreenBeam", green ? 1f : 0f);
        Graphics.DrawMesh(MeshPool.plane10, matrix, material, 0, null, 0, properties);
    }
}
