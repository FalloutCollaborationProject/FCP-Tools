namespace FCP.Core;

[UsedImplicitly]
public class CharacterRelation
{
    public PawnRelationDef relation;
    public CharacterDef otherCharacter;
}

[UsedImplicitly]
public class CharacterRelationDefinition : CharacterBaseDefinition
{
    public List<CharacterRelation> relations = [];

    public override bool AppliesPreGeneration => false;
    public override bool AppliesPostGeneration => !relations.NullOrEmpty();

    public override void ApplyToPawn(Pawn pawn)
    {
        if (Find.FactionManager?.OfPlayer == null)
            return;

        foreach (CharacterRelation rel in relations)
        {
            if (rel?.relation == null || rel.otherCharacter == null)
                continue;

            Pawn otherPawn = UniqueCharactersTracker.Instance.GetOrGenPawn(rel.otherCharacter);
            if (otherPawn == null || otherPawn == pawn)
                continue;

            if (rel.relation == PawnRelationDefOf.Child)
                AddRelation(otherPawn, PawnRelationDefOf.Parent, pawn);
            else if (rel.relation == PawnRelationDefOf.Sibling)
                AddSibling(pawn, otherPawn);
            else
                AddRelation(pawn, rel.relation, otherPawn);
        }
    }

    private static void AddRelation(Pawn pawn, PawnRelationDef def, Pawn other)
    {
        if (!pawn.relations.DirectRelationExists(def, other) && (!def.reflexive || !other.relations.DirectRelationExists(def, pawn)))
            pawn.relations.AddDirectRelation(def, other);
    }

    private static void AddSibling(Pawn pawn, Pawn other)
    {
        if (PawnRelationDefOf.Sibling.Worker.InRelation(pawn, other))
            return;

        var request = new PawnGenerationRequest(pawn.kindDef, pawn.Faction);
        PawnRelationDefOf.Sibling.Worker.CreateRelation(pawn, other, ref request);
    }
}
