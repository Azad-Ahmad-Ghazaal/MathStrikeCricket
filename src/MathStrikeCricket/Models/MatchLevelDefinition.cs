namespace MathStrikeCricket.Models;

/// <summary>Cricket format used by a historical final or a current squad snapshot.</summary>
public enum CricketFormat
{
    Test,
    ODI,
    T20I
}

/// <summary>
/// Identifies a real historic final selected as the inspiration for a challenge level.
/// Historical scorecards are intentionally not guessed; they are loaded only after verification.
/// </summary>
public sealed class MatchLevelDefinition
{
    public int LevelNumber { get; init; }
    public string MatchTitle { get; init; } = string.Empty;
    public string Tournament { get; init; } = string.Empty;
    public int Year { get; init; }
    public CricketFormat Format { get; init; }
    public string TeamA { get; init; } = string.Empty;
    public string TeamB { get; init; } = string.Empty;
    public string HistoricalResult { get; init; } = string.Empty;
    public string ScorecardSource { get; init; } = string.Empty;
    public bool ScorecardVerified { get; init; }

    public void Validate()
    {
        if (LevelNumber is < 1 or > 11)
            throw new InvalidOperationException("Level number must be between 1 and 11.");
        if (Year < 1900 || string.IsNullOrWhiteSpace(MatchTitle) ||
            string.IsNullOrWhiteSpace(Tournament) ||
            string.IsNullOrWhiteSpace(TeamA) || string.IsNullOrWhiteSpace(TeamB))
            throw new InvalidOperationException("A level needs a valid year, title, tournament and both teams.");
        if (TeamA.Equals(TeamB, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("A final must contain two different teams.");
        if (ScorecardVerified && string.IsNullOrWhiteSpace(ScorecardSource))
            throw new InvalidOperationException("Verified scorecards must include their source.");
    }
}