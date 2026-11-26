using System.Collections.Generic;

public enum DepartmentType
{
    Accounting = 0,
    Logistics = 1,
    Research = 2,
    Outreach = 3
}

/// <summary>
/// Server-only record of which client controls which department(s).
/// Static, so it survives the lobby -> desk scene load (the host process stays alive).
/// Filled by GameStarter, consumed by DepartmentSpawner.
/// </summary>
public static class PlayerAssignments
{
    static readonly Dictionary<ulong, List<DepartmentType>> map = new();

    public static IReadOnlyDictionary<ulong, List<DepartmentType>> All => map;

    public static void Clear() => map.Clear();

    public static void Add(ulong clientId, DepartmentType dept)
    {
        if (!map.TryGetValue(clientId, out var list))
        {
            list = new List<DepartmentType>();
            map[clientId] = list;
        }
        if (!list.Contains(dept)) list.Add(dept);
    }
}
