namespace MathStrikeCricket.Models;

/// <summary>A team owns an editable squad that can be extended before a match.</summary>
public sealed class Team
{
    private readonly List<Player> _squad;

    public string Name { get; }
    public string CountryCode { get; }
    public IReadOnlyList<Player> Squad => _squad.AsReadOnly();

    public Team(string name, string countryCode, IEnumerable<Player> squad)
    {
        Name = name;
        CountryCode = countryCode;
        _squad = squad.ToList();
    }

    /// <summary>Adds a squad player while preventing duplicate names.</summary>
    public bool AddPlayer(Player player)
    {
        if (_squad.Any(existing => string.Equals(existing.Name, player.Name, StringComparison.OrdinalIgnoreCase)))
            return false;
        _squad.Add(player);
        return true;
    }

    public override string ToString() => Name;
}
