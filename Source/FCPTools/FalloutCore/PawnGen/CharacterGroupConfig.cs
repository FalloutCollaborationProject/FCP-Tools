namespace FCP.Core;

internal readonly record struct CharacterGroupConfig(
    List<CharacterDef> Characters,
    float Chance,
    TraderKindDef DedicatedTraderKind = null,
    List<TraderKindDef> TraderKinds = null,
    Dictionary<CharacterDef, TraderKindDef> CharacterTraderKinds = null)
{
    internal static CharacterGroupConfig? For(PawnGroupMaker maker) => maker switch
    {
        GroupMakerWithCustomChar normal => new(normal.characterDefs, normal.characterChance),
        GroupMakerWithCustomTraderChar dedicated => new(dedicated.characterDefs, 1f, dedicated.traderKind),
        GroupMakerWithTraderKind trader => new(trader.characterDefs, trader.characterChance,
            TraderKinds: trader.traderKinds, CharacterTraderKinds: trader.characterTraderKinds),
        _ => null
    };

    internal CharacterDef PickAvailable(UniqueCharactersTracker tracker, Faction faction)
    {
        var candidates = Characters.ToList();
        while (candidates.Count > 0)
        {
            int index = Rand.Range(0, candidates.Count);
            CharacterDef candidate = candidates[index];
            if (tracker.CanJoinEncounter(candidate, faction))
                return candidate;
            candidates.RemoveAt(index);
        }

        return null;
    }
}

[StaticConstructorOnStartup]
internal static class CharacterGroupValidation
{
    static CharacterGroupValidation()
    {
        foreach (FactionDef faction in DefDatabase<FactionDef>.AllDefsListForReading)
        {
            if (faction.pawnGroupMakers == null)
                continue;

            foreach (PawnGroupMaker maker in faction.pawnGroupMakers)
            {
                if (CharacterGroupConfig.For(maker) is not { } config)
                    continue;

                string context = $"{faction.defName} ({maker.GetType().Name}, {maker.kindDef?.defName})";
                if (!float.IsFinite(config.Chance) || config.Chance < 0f || config.Chance > 1f)
                    Log.Error($"{context} has characterChance outside [0, 1].");
                if (config.Characters == null || config.Characters.Any(def => def == null))
                    Log.Error($"{context} has a missing character reference.");
                if (maker is GroupMakerWithCustomTraderChar && config.DedicatedTraderKind == null)
                    Log.Error($"{context} has no dedicated trader kind.");
                if (config.CharacterTraderKinds?.Any(binding =>
                        config.Characters?.Contains(binding.Key) != true || binding.Value == null) == true)
                    Log.Error($"{context} has an invalid character trader binding.");
            }
        }
    }
}
