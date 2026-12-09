using Waylith.Injection;

namespace FCP.Core;

internal static class CharacterExtensions
{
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
