using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FCP.Core.Robotics
{
    public class RobotChargeGraphics : DefModExtension
    {
        public AbilityDef ability;
        public List<string> texPaths = new List<string>();

        [Unsaved]
        private Graphic[] graphics;

        public void Init(GraphicData data)
        {
            Shader shader = data.shaderType?.Shader ?? ShaderDatabase.Cutout;
            graphics = texPaths.Select(path => GraphicDatabase.Get<Graphic_Multi>(path, shader, data.drawSize, data.color, data.colorTwo)).ToArray();
        }

        public Graphic GraphicFor(Pawn pawn)
        {
            Ability charged = pawn.abilities?.GetAbility(ability);
            if (graphics == null || charged == null || charged.RemainingCharges >= graphics.Length)
            {
                return null;
            }
            return graphics[charged.RemainingCharges];
        }
    }

    [StaticConstructorOnStartup]
    public static class RobotChargeGraphicsCache
    {
        static RobotChargeGraphicsCache()
        {
            foreach (PawnKindDef kind in DefDatabase<PawnKindDef>.AllDefs)
            {
                RobotChargeGraphics ext = kind.race?.GetModExtension<RobotChargeGraphics>();
                GraphicData data = kind.lifeStages?.LastOrDefault()?.bodyGraphicData;
                if (ext != null && data != null)
                {
                    ext.Init(data);
                }
            }
        }
    }
}
