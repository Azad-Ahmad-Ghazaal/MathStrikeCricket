namespace MathStrikeCricket.Models;

/// <summary>
/// A team contains a squad from which the user can choose the Playing XI.
/// </summary>
public sealed class Team
{
    public string Name { get; }
    public string CountryCode { get; }
    public IReadOnlyList<Player> Squad { get; }

    public Team(string name, string countryCode, IEnumerable<Player> squad)
    {
        Name = name;
        CountryCode = countryCode;
        Squad = squad.ToList().AsReadOnly();
    }

    public override string ToString() => Name;
}
