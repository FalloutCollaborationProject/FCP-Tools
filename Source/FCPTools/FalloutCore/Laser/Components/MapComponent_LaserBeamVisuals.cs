using System.Runtime.InteropServices;
using UnityEngine;

namespace FCP.Core.Laser;

[UsedImplicitly]
public sealed class MapComponent_LaserBeamVisuals(Map map) : MapComponent(map)
{
    private static readonly int BeamId = Shader.PropertyToID("_Beam");
    private static readonly int GreenBeamId = Shader.PropertyToID("_GreenBeam");

    private readonly record struct BeamTrail(
        Matrix4x4 Matrix, IntVec3 EndCell, float Length, int Launch, int Id, int Impact, bool Green);

    private readonly List<BeamTrail> trails = new List<BeamTrail>();
    private MaterialPropertyBlock properties;

    public void Remember(Vector3 start, Vector3 end, int launch, int id, float width, bool green)
    {
        Vector3 delta = (end - start).Yto0();
        float length = delta.magnitude;
        if (length <= 0f)
            return;

        Vector3 center = (start + end) * 0.5f + Vector3.up;
        var matrix = Matrix4x4.TRS(center, Quaternion.LookRotation(delta), new Vector3(width, 1f, length));
        trails.Add(new BeamTrail(matrix, end.ToIntVec3(), length, launch, id, Find.TickManager.TicksGame, green));
    }

    public override void MapComponentTick()
    {
        if (trails.Count == 0)
            return;

        // Impacts are appended in tick order, so expired trails form a single prefix.
        int expired = CountExpired(CollectionsMarshal.AsSpan(trails), Find.TickManager.TicksGame);
        if (expired > 0)
            trails.RemoveRange(0, expired);
    }

    private static int CountExpired(ReadOnlySpan<BeamTrail> span, int tick)
    {
        int expired = 0;
        while (expired < span.Length && tick - span[expired].Impact >= 6)
            expired++;
        return expired;
    }

    public override void MapComponentDraw()
    {
        if (trails.Count == 0 || LaserProjectile.BeamMaterial.Value is not { } material)
            return;

        int tick = Find.TickManager.TicksGame;
        foreach (ref readonly BeamTrail trail in CollectionsMarshal.AsSpan(trails))
        {
            if (trail.EndCell.Fogged(map))
                continue;

            DrawBeamMesh(trail.Matrix, trail.Length, material, tick - trail.Launch, trail.Id,
                trail.Green, tick - trail.Impact);
        }
    }

    public void DrawBeam(Vector3 pos, Quaternion rotation, float length, Material material,
        int launch, int id, float width, bool green, int impactAge = 0)
    {
        if (length <= 0f)
            return;

        var matrix = Matrix4x4.TRS(pos, rotation, new Vector3(width, 1f, length));
        DrawBeamMesh(in matrix, length, material, Find.TickManager.TicksGame - launch, id, green, impactAge);
    }

    private void DrawBeamMesh(in Matrix4x4 matrix, float length, Material material, int age, int id,
        bool green, int impactAge)
    {
        properties ??= new MaterialPropertyBlock();
        properties.SetVector(BeamId, new Vector4(length, age / 60f, id % 1024, impactAge));
        properties.SetFloat(GreenBeamId, green ? 1f : 0f);
        Graphics.DrawMesh(MeshPool.plane10, matrix, material, 0, null, 0, properties);
    }
}
