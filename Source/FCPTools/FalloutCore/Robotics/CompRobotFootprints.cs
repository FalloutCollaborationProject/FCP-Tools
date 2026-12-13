using UnityEngine;
using Verse;

namespace FCP.Core.Robotics
{
    public class CompProperties_RobotFootprints : CompProperties
    {
        public FleckDef fleckDef;
        public float stride = 1.2f;
        public float sideOffset = 0.5f;
        public float size = 1f;

        public CompProperties_RobotFootprints()
        {
            compClass = typeof(CompRobotFootprints);
        }
    }

    public class CompRobotFootprints : ThingComp
    {
        private Vector3 lastPrintPos;
        private bool lastPrintRight;

        public CompProperties_RobotFootprints Props => (CompProperties_RobotFootprints)props;

        public override void CompTick()
        {
            if (!parent.IsHashIntervalTick(5))
            {
                return;
            }

            Pawn pawn = (Pawn)parent;
            if (!pawn.Spawned || !pawn.pather.Moving)
            {
                lastPrintPos = pawn.DrawPos;
                return;
            }

            Vector3 drawPos = pawn.DrawPos;
            Vector3 delta = drawPos - lastPrintPos;
            if (delta.MagnitudeHorizontalSquared() < Props.stride * Props.stride)
            {
                return;
            }

            Vector3 dir = delta.normalized;
            Vector3 loc = drawPos + dir.RotatedBy(lastPrintRight ? 90f : -90f) * Props.sideOffset;
            lastPrintPos = drawPos;
            lastPrintRight = !lastPrintRight;

            if (!loc.ShouldSpawnMotesAt(pawn.Map))
            {
                return;
            }

            FleckCreationData data = FleckMaker.GetDataStatic(loc, pawn.Map, Props.fleckDef, Props.size);
            data.rotation = dir.AngleFlat();
            pawn.Map.flecks.CreateFleck(data);
        }
    }
}
