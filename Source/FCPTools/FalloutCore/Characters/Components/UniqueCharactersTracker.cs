using RimWorld.Planet;

namespace FCP.Core;

[UsedImplicitly]
public class UniqueCharactersTracker : WorldComponent
{
    public static UniqueCharactersTracker Instance { get; private set; }

    private List<UniqueCharacter> characters = [];
    private HashSet<CharacterDef> pendingRelationships = [];
    private HashSet<ThingDef> spawnedUniqueThings = [];

    private readonly Dictionary<CharacterDef, UniqueCharacter> charactersByDef = new Dictionary<CharacterDef, UniqueCharacter>();
    private readonly Dictionary<Pawn, UniqueCharacter> charactersByPawn = new Dictionary<Pawn, UniqueCharacter>();

    public UniqueCharactersTracker(World world) : base(world)
    {
        Instance = this;
    }

    public bool CharacterPawnExists(CharacterDef charDef)
    {
        return charactersByDef.TryGetValue(charDef, out var character) && character.PawnExists();
    }

    public bool CharacterPawnExistsAlive(CharacterDef charDef)
    {
        return charactersByDef.TryGetValue(charDef, out var character) && character.PawnExists() && !character.pawn.Dead;
    }

    public bool CharacterPawnDead(CharacterDef charDef)
    {
        return charDef != null && charactersByDef.TryGetValue(charDef, out var character)
            && character.pawn is { Dead: true };
    }

    internal bool CanJoinEncounter(CharacterDef def, Faction faction)
    {
        if (def == null || CharacterPawnDead(def))
            return false;
        if (!TryGetExistingPawn(def, out Pawn pawn))
            return true;

        return pawn.Faction == faction && !pawn.Spawned && pawn.holdingOwner == null
            && world.worldPawns.GetSituation(pawn) == WorldPawnSituation.Free;
    }

    public bool CharacterPawnSpawned(CharacterDef charDef)
    {
        return charactersByDef.TryGetValue(charDef, out var character) && character.PawnExists() && character.pawn.Spawned;
    }

    public bool TryGetPawnCharacter(Pawn pawn, out UniqueCharacter character)
    {
        return charactersByPawn.TryGetValue(pawn, out character);
    }

    public bool IsUniquePawn(Pawn pawn)
    {
        return TryGetPawnCharacter(pawn, out _);
    }

    public bool TryGetExistingPawn(CharacterDef charDef, out Pawn pawn)
    {
        if (charactersByDef.TryGetValue(charDef, out var character) && character.PawnExists())
        {
            pawn = character.pawn;
            return true;
        }

        pawn = null;
        return false;
    }

    public bool IsUniqueThingCreated(ThingDef def)
    {
        return spawnedUniqueThings.Contains(def);
    }

    public void Notify_UniqueThingSpawned(ThingDef def)
    {
        spawnedUniqueThings.Add(def);
    }

    public void Notify_UniqueThingDestroyed(ThingDef def)
    {
        spawnedUniqueThings.Remove(def);
    }

    public Pawn GetOrGenPawn(CharacterDef charDef, PawnGenerationRequest? requestParams = null, Faction forcedFaction = null)
    {
        if (TryGetExistingPawn(charDef, out Pawn existing))
            return existing;

        charactersByDef.TryGetValue(charDef, out var character);

        PawnGenerationRequest request = requestParams ?? new PawnGenerationRequest(charDef.pawnKind);
        request.KindDef ??= charDef.pawnKind;

        if (request.Faction == null)
        {
            if (forcedFaction != null)
            {
                request.Faction = forcedFaction;
            }
            else if (charDef.faction != null)
            {
                request.Faction = Find.FactionManager.FirstFactionOfDef(charDef.faction);
                if (request.Faction == null) 
                    FCPLog.Warning($"Failed to find existing faction of def {charDef.faction.defName} for character {charDef.defName}");
            }
        }
        
        request.ForceGenerateNewPawn = true;

        if (charDef.xenotype != null)
        {
            request.ForcedXenotype = charDef.xenotype;
            request.ForcedCustomXenotype = null;
        }

        CharacterDefinitionUtils.ApplyRequestDefinitions(ref request, charDef.definitions);
        Pawn pawn = PawnGenerator.GeneratePawn(request);

        if (character == null)
        {
            character = new UniqueCharacter(charDef);
            characters.Add(character);
            charactersByDef.Add(charDef, character);
        }
        else if (character.pawn != null)
        {
            charactersByPawn.Remove(character.pawn);
        }

        character.pawn = pawn;
        charactersByPawn[pawn] = character;
        world.worldPawns.PassToWorld(pawn, PawnDiscardDecideMode.KeepForever);

        ApplyInitialDefinitions(pawn, charDef.definitions.Where(def => !IsCharacterLink(def)));
        ApplyInitialDefinitions(pawn, charDef.definitions.OfType<CharacterAnimalCompanionDefinition>());
        if (world.factionManager.OfPlayer == null)
        {
            if (charDef.definitions.Any(def => def is CharacterRelationDefinition))
                pendingRelationships.Add(charDef);
        }
        else
        {
            ApplyInitialDefinitions(pawn, charDef.definitions.OfType<CharacterRelationDefinition>());
        }

        return pawn;
    }

    private static bool IsCharacterLink(CharacterBaseDefinition definition)
        => definition is CharacterRelationDefinition or CharacterAnimalCompanionDefinition;

    private static void ApplyInitialDefinitions(Pawn pawn, IEnumerable<CharacterBaseDefinition> definitions)
    {
        foreach (var definition in definitions)
        {
            try
            {
                if (definition?.AppliesPostGeneration == true)
                    definition.ApplyToPawn(pawn);
            }
            catch (Exception exception)
            {
                Log.Error($"Failed to initialize {pawn} with {definition?.GetType().Name}: {exception}");
            }
        }
    }

    public bool RefreshPawnDefinitions(CharacterDef def, IEnumerable<CharacterBaseDefinition> definitions)
    {
        if (!TryGetExistingPawn(def, out Pawn pawn) || pawn.Dead)
            return false;

        ApplyInitialDefinitions(pawn, definitions);
        return true;
    }

    public override void WorldComponentTick()
    {
        if (pendingRelationships.Count == 0 || world.factionManager.OfPlayer == null)
            return;

        var pending = pendingRelationships.ToArray();
        pendingRelationships.Clear();
        foreach (var def in pending)
        {
            if (def != null && TryGetExistingPawn(def, out Pawn pawn))
                ApplyInitialDefinitions(pawn, def.definitions.OfType<CharacterRelationDefinition>());
        }
    }

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        Instance = this;

        if (fromLoad)
            RebuildDictionaries();
    }

    private void RebuildDictionaries()
    {
        charactersByDef.Clear();
        charactersByPawn.Clear();

        foreach (UniqueCharacter character in characters)
        {
            if (character.def != null)
                charactersByDef[character.def] = character;
            if (character.pawn != null)
                charactersByPawn[character.pawn] = character;
        }
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref characters, "character", lookMode: LookMode.Deep, saveDestroyedThings: true);
        Scribe_Collections.Look(ref pendingRelationships, "pendingCharacterRelationships", LookMode.Def);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
            pendingRelationships ??= [];
        Scribe_Collections.Look(ref spawnedUniqueThings, "spawnedUniqueThings", LookMode.Def);
    }
}
