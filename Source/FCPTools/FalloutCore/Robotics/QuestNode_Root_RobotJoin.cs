using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;

namespace FCP.Core.Robotics
{
    public class QuestNode_Root_RobotJoin : QuestNode_Root_WandererJoin
    {
        private const int TimeoutTicks = 30000;

        public SlateRef<PawnKindDef> kindDef;

        public SlateRef<string> presetId;

        public SlateRef<FactionDef> requiredAlly;

        public SlateRef<string> letterLabelKey;

        public SlateRef<string> letterTextKey;

        private string signalAccept;
        private string signalReject;

        protected override bool TestRunInt(Slate slate)
        {
            FactionDef allyDef = requiredAlly.GetValue(slate);
            if (allyDef != null && Find.FactionManager.FirstFactionOfDef(allyDef)?.PlayerRelationKind != FactionRelationKind.Ally)
            {
                return false;
            }

            return base.TestRunInt(slate);
        }

        protected override void RunInt()
        {
            base.RunInt();
            Quest quest = QuestGen.quest;
            quest.Delay(TimeoutTicks, delegate
            {
                QuestGen_End.End(quest, QuestEndOutcome.Fail);
            });
        }

        public override Pawn GeneratePawn()
        {
            return GeneratePawn_NewTemp(null);
        }

        public override Pawn GeneratePawn_NewTemp(Map map)
        {
            PawnKindDef kind = kindDef.GetValue(QuestGen.slate);
            Pawn pawn;
            WildRobotSpawn_Patch.Suppress = true;
            try
            {
                pawn = PawnGenerator.GeneratePawn(kind);
            }
            finally
            {
                WildRobotSpawn_Patch.Suppress = false;
            }

            string preset = presetId.GetValue(QuestGen.slate);
            if (!preset.NullOrEmpty())
            {
                pawn.GetComp<CompProtectronLoadout>()?.ApplyPreset(preset);
            }

            if (!pawn.IsWorldPawn())
            {
                Find.WorldPawns.PassToWorld(pawn);
            }
            return pawn;
        }

        protected override void AddSpawnPawnQuestParts(Quest quest, Map map, Pawn pawn)
        {
            signalAccept = QuestGenUtility.HardcodedSignalWithQuestID("Accept");
            signalReject = QuestGenUtility.HardcodedSignalWithQuestID("Reject");

            quest.Signal(signalAccept, delegate
            {
                quest.SetFaction(Gen.YieldSingle(pawn), Faction.OfPlayer);
                quest.PawnsArrive(Gen.YieldSingle(pawn), null, map.Parent);
                QuestGen_End.End(quest, QuestEndOutcome.Success);
            });

            quest.Signal(signalReject, delegate
            {
                QuestGen_End.End(quest, QuestEndOutcome.Fail);
            });
        }

        [System.Obsolete]
        public override void SendLetter(Quest quest, Pawn pawn)
        {
            string labelKey = letterLabelKey.GetValue(QuestGen.slate) ?? "FCP_LetterLabel_RobotJoins";
            string textKey = letterTextKey.GetValue(QuestGen.slate) ?? "FCP_Letter_RobotJoins";
            TaggedString letterTitle = labelKey.Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
            TaggedString letterText = textKey.Translate(pawn.Named("PAWN")).AdjustedFor(pawn);
            ChoiceLetter_AcceptJoinerScenario choiceLetter = (ChoiceLetter_AcceptJoinerScenario)LetterMaker.MakeLetter(letterTitle, letterText, FCPDefOf.FCP_Letter_AcceptRobotJoin);
            choiceLetter.signalAccept = signalAccept;
            choiceLetter.signalReject = signalReject;
            choiceLetter.quest = quest;
            choiceLetter.overrideMap = Find.AnyPlayerHomeMap;
            choiceLetter.StartTimeout(TimeoutTicks);
            Find.LetterStack.ReceiveLetter(choiceLetter);
        }
    }
}
