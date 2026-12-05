namespace MathStrikeCricket.Models;

/// <summary>
/// Verified headline scorecard data for a historical final.
/// Detailed player-by-player rows are added only when the complete source scorecard is transcribed.
/// </summary>
public sealed class HistoricalMatchScorecard
{
    public int LevelNumber { get; init; }
    public string FirstInningsTeam { get; init; } = string.Empty;
    public int FirstInningsRuns { get; init; }
    public int FirstInningsWickets { get; init; }
    public string FirstInningsOvers { get; init; } = string.Empty;
    public string SecondInningsTeam { get; init; } = string.Empty;
    public int SecondInningsRuns { get; init; }
    public int SecondInningsWickets { get; init; }
    public string SecondInningsOvers { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
    public string OfficialScorecardUrl { get; init; } = string.Empty;
    public string CrossCheckUrl { get; init; } = string.Empty;

    public void Validate()
    {
        if (LevelNumber is < 1 or > 10 ||
            string.IsNullOrWhiteSpace(FirstInningsTeam) ||
            string.IsNullOrWhiteSpace(SecondInningsTeam) ||
            FirstInningsRuns < 0 || SecondInningsRuns < 0 ||
            FirstInningsWickets is < 0 or > 10 ||
            SecondInningsWickets is < 0 or > 10 ||
            string.IsNullOrWhiteSpace(FirstInningsOvers) ||
            string.IsNullOrWhiteSpace(SecondInningsOvers) ||
            string.IsNullOrWhiteSpace(Result) ||
            !Uri.TryCreate(OfficialScorecardUrl, UriKind.Absolute, out _) ||
            !Uri.TryCreate(CrossCheckUrl, UriKind.Absolute, out _))
            throw new InvalidOperationException("Historical scorecard summary is incomplete or invalid.");
    }
}
