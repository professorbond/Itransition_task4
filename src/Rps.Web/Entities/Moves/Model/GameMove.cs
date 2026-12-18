namespace Rps.Web.Entities.Moves.Model;

public sealed record GameMove(Guid Id, string Name, string? StandardKey = null, bool Renamed = false)
{
    public bool IsGenerated => StandardKey is null && !Renamed;

    public string? StandardIcon => StandardKey is { } key && !Renamed ? $"icons/{key}.svg" : null;

    public static GameMove Create(string name, string? standardKey = null) =>
        new(Guid.NewGuid(), name, standardKey);
}
