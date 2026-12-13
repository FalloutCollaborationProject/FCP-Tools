namespace FCP.Core.Ghouls;

public static class GhoulUtility
{
    public static bool IsGhoul(Pawn pawn) => pawn.IsGhoul();
}

public static class GhoulExtensions
{
    public static bool IsGhoul(this Pawn pawn)
    {
        var genes = pawn?.genes?.GenesListForReading;
        if (genes == null)
            return false;

        for (int i = 0; i < genes.Count; i++)
        {
            if (genes[i] is IGhoulGene && genes[i].Active)
                return true;
        }
        return false;
    }
}
