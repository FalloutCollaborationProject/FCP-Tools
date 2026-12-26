namespace FCP.Core;

public class CompUseEffect_LearnResearch : CompUseEffect
{
    public CompProperties_UseEffect_LearnResearch Props => (CompProperties_UseEffect_LearnResearch)props;

    public override AcceptanceReport CanBeUsedBy(Pawn p)
    {
        if (Props.project.IsFinished)
            return "FCP_ResearchAlreadyKnown".Translate(Props.project.LabelCap);
        return base.CanBeUsedBy(p);
    }

    public override void DoEffect(Pawn usedBy)
    {
        base.DoEffect(usedBy);
        Find.ResearchManager.FinishProject(Props.project, researcher: usedBy);
    }
}
