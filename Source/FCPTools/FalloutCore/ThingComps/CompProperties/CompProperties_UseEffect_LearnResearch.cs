namespace FCP.Core;

public class CompProperties_UseEffect_LearnResearch : CompProperties_UseEffect
{
    public CompProperties_UseEffect_LearnResearch()
    {
        compClass = typeof(CompUseEffect_LearnResearch);
    }

    public ResearchProjectDef project;
}
