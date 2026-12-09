using System.Collections;

namespace FCP.Core;

[StaticConstructorOnStartup]
public static class CharacterRoleUtils
{
    private static readonly Dictionary<Type, IList> RoleRegistry = new Dictionary<Type, IList>();

    private static readonly Dictionary<FactionDef, CharacterDefWithRole<CharacterRole_FactionLeader>[]> LeadersByFaction;

    internal static IReadOnlyList<CharacterDefWithRole<CharacterRole_FactionLeader>> GetLeaders(FactionDef faction)
        => LeadersByFaction.GetValueOrDefault(faction) ?? [];

    public static IReadOnlyList<CharacterDefWithRole<TRole>> GetAllWithRole<TRole>() where TRole : CharacterRole
    {
        if (RoleRegistry.TryGetValue(typeof(TRole), out IList roleList))
        {
            return (List<CharacterDefWithRole<TRole>>)roleList;
        }

        return new List<CharacterDefWithRole<TRole>>();
    }
    
    public static IReadOnlyList<Type> GetAllRoleTypes()
    {
        return RoleRegistry.Keys.ToList(); 
    }
    
    static CharacterRoleUtils()
    {
        foreach (CharacterDef characterDef in DefDatabase<CharacterDef>.AllDefsListForReading)
        {
            foreach (CharacterRole role in characterDef.roles)
            {
                if (role == null)
                    continue;
                Type roleType = role.GetType();

                if (!RoleRegistry.ContainsKey(roleType))
                {
                    Type listType = typeof(List<>).MakeGenericType(typeof(CharacterDefWithRole<>).MakeGenericType(roleType));
                    
                    RoleRegistry[roleType] = (IList)Activator.CreateInstance(listType);
                }

                var defWithRole = Activator.CreateInstance(
                    typeof(CharacterDefWithRole<>).MakeGenericType(roleType),
                    characterDef,
                    role
                );
                RoleRegistry[roleType].Add(defWithRole);
            }
        }
        LeadersByFaction = GetAllWithRole<CharacterRole_FactionLeader>()
            .Where(entry => entry.characterDef.faction != null)
            .GroupBy(entry => entry.characterDef.faction)
            .ToDictionary(group => group.Key, group => group.OrderByDescending(entry => entry.role.seniority).ToArray());
    }
}
