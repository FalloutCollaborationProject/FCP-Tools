namespace FCP.Core;

[UsedImplicitly]
public class CharacterDef : Def
{
    public PawnKindDef pawnKind;
    public XenotypeDef xenotype;
    public FactionDef faction;
    [UsedImplicitly] public List<CharacterBaseDefinition> definitions = [];
    [UsedImplicitly] public List<CharacterRole> roles = [];

    public override IEnumerable<string> ConfigErrors()
    {
        foreach (string error in base.ConfigErrors())
            yield return error;

        if (pawnKind == null)
            yield return "has no pawn kind";
        if (definitions.Any(definition => definition == null))
            yield return "has a missing character definition entry";
        if (roles.Any(role => role == null))
            yield return "has a missing character role entry";

        foreach (var linked in definitions.OfType<CharacterRelationDefinition>())
        {
            if (linked.relations.Any(relation => relation?.relation == null
                    || relation.otherCharacter == null || relation.otherCharacter == this))
                yield return "has an invalid relationship entry";
        }

        foreach (var companion in definitions.OfType<CharacterAnimalCompanionDefinition>())
        {
            if (companion.animalCharacterDef == null || companion.animalCharacterDef == this)
                yield return "has an invalid animal companion";
        }

        if (faction == null && roles.OfType<CharacterRole_FactionLeader>().Any())
            yield return "has a faction leader role without a faction";
    }
}
