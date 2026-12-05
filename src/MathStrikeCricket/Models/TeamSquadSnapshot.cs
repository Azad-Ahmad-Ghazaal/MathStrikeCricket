using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>One player in a published national squad list.</summary>
public sealed class SquadPlayer
{
    public string Name { get; init; } = string.Empty;
    public string Role { get; init; } = "Unspecified";
}

/// <summary>
/// A dated squad announcement for one team and format.
/// It is a published selection list, not a guarantee of the XI for every match.
/// </summary>
public sealed class TeamSquadSnapshot
{
    public string TeamName { get; init; } = string.Empty;
    public CricketFormat Format { get; init; }
    public DateOnly AnnouncementDate { get; init; }
    public string SourceUrl { get; init; } = string.Empty;
    public IReadOnlyList<SquadPlayer> Players { get; init; } = [];

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TeamName) || string.IsNullOrWhiteSpace(SourceUrl))
            throw new InvalidOperationException("Squad team and source are required.");
        if (Players.Count == 0 || Players.Any(player => string.IsNullOrWhiteSpace(player.Name)))
            throw new InvalidOperationException("Squad must contain named players.");
        if (Players.Select(player => player.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Players.Count)
            throw new InvalidOperationException("A squad cannot contain duplicate player names.");
    }
}