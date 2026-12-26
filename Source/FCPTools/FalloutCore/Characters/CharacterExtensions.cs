using Prepatcher;
using RimWorld.Planet;
using Waylith.Injection;

namespace FCP.Core;

public static class CharacterExtensions
{
    [PrepatcherField]
    [InjectComponent]
    private static UniqueCharactersTracker GetUniqueCharacters(World world)
        => throw new InvalidOperationException("World.UniqueCharacters was not injected.");

    extension(World world)
    {
        public UniqueCharactersTracker UniqueCharacters => GetUniqueCharacters(world);
    }

    extension(Find)
    {
        public static UniqueCharactersTracker UniqueCharacters => Find.World?.UniqueCharacters;
    }

    extension(Pawn pawn)
    {
        [InjectedField]
        internal UniqueCharacter FcpCharacter
        {
            get => throw new InvalidOperationException("Pawn.FcpCharacter was not injected.");
            set => throw new InvalidOperationException("Pawn.FcpCharacter was not injected.");
        }

        internal CharacterDef CharacterDefinition => pawn.FcpCharacter?.def;
    }

    extension(ref PawnGenerationRequest request)
    {
        internal void ApplyCharacterDefinitions(CharacterDef def)
            => CharacterDefinitionUtils.ApplyRequestDefinitions(ref request, def.definitions);
    }
}
