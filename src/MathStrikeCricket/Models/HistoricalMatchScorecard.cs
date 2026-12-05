namespace MathStrikeCricket.Models;

/// <summary>A batter's historical innings figures.</summary>
public sealed class HistoricalBatterLine
{
    public string PlayerName { get; init; } = string.Empty;
    public string Dismissal { get; init; } = string.Empty;
    public int Runs { get; init; }
    public int Balls { get; init; }
    public int Fours { get; init; }
    public int Sixes { get; init; }
    public bool NotOut { get; init; }
}

/// <summary>A bowler's historical innings figures. Overs are stored as legal balls.</summary>
public sealed class HistoricalBowlerLine
{
    public string PlayerName { get; init; } = string.Empty;
    public int OversInBalls { get; init; }
    public int Maidens { get; init; }
    public int RunsConceded { get; init; }
    public int Wickets { get; init; }
    public int Wides { get; init; }
    public int NoBalls { get; init; }
}

/// <summary>Verified headline and player-by-player scorecard data for a historical final.</summary>
public sealed class HistoricalMatchScorecard
{
    public int LevelNumber { get; init; }
    public string FirstInningsTeam { get; init; } = string.Empty;
    public int FirstInningsRuns { get; init; }
    public int FirstInningsWickets { get; init; }
    public int FirstInningsExtras { get; init; }
    public string FirstInningsOvers { get; init; } = string.Empty;
    public string SecondInningsTeam { get; init; } = string.Empty;
    public int SecondInningsRuns { get; init; }
    public int SecondInningsWickets { get; init; }
    public int SecondInningsExtras { get; init; }
    public string SecondInningsOvers { get; init; } = string.Empty;
    public string Result { get; init; } = string.Empty;
    public string OfficialScorecardUrl { get; init; } = string.Empty;
    public string CrossCheckUrl { get; init; } = string.Empty;
    public IReadOnlyList<HistoricalBatterLine> FirstInningsBatting { get; init; } = [];
    public IReadOnlyList<HistoricalBatterLine> SecondInningsBatting { get; init; } = [];
    public IReadOnlyList<HistoricalBowlerLine> FirstInningsBowling { get; init; } = [];
    public IReadOnlyList<HistoricalBowlerLine> SecondInningsBowling { get; init; } = [];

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

        if (FirstInningsExtras < 0 || SecondInningsExtras < 0 ||
            FirstInningsBatting.Sum(line => line.Runs) + FirstInningsExtras != FirstInningsRuns ||
            SecondInningsBatting.Sum(line => line.Runs) + SecondInningsExtras != SecondInningsRuns)
            throw new InvalidOperationException("Batter runs plus extras must equal the innings total.");

        if (FirstInningsBowling.Sum(line => line.OversInBalls) != ParseOvers(FirstInningsOvers) ||
            SecondInningsBowling.Sum(line => line.OversInBalls) != ParseOvers(SecondInningsOvers))
            throw new InvalidOperationException("Bowling legal-ball totals must match the innings overs.");

        if (FirstInningsBatting.Count == 0 || SecondInningsBatting.Count == 0 ||
            FirstInningsBowling.Count == 0 || SecondInningsBowling.Count == 0)
            throw new InvalidOperationException("Both innings need batting and bowling scorecard rows.");

        if (FirstInningsBatting.Any(IsInvalidBatter) || SecondInningsBatting.Any(IsInvalidBatter) ||
            FirstInningsBowling.Any(IsInvalidBowler) || SecondInningsBowling.Any(IsInvalidBowler))
            throw new InvalidOperationException("A scorecard row contains invalid player statistics.");
    }

    private static int ParseOvers(string overs)
    {
        string[] parts = overs.Split('.');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int completeOvers) ||
            !int.TryParse(parts[1], out int balls) || completeOvers < 0 || balls is < 0 or > 5)
            throw new InvalidOperationException("Overs must use cricket notation, such as 19.3.");
        return completeOvers * 6 + balls;
    }

    private static bool IsInvalidBatter(HistoricalBatterLine line) =>
        string.IsNullOrWhiteSpace(line.PlayerName) || line.Runs < 0 || line.Balls < 0 ||
        line.Fours < 0 || line.Sixes < 0 || line.Fours * 4 + line.Sixes * 6 > line.Runs;

    private static bool IsInvalidBowler(HistoricalBowlerLine line) =>
        string.IsNullOrWhiteSpace(line.PlayerName) || line.OversInBalls < 0 ||
        line.Maidens < 0 || line.RunsConceded < 0 || line.Wickets < 0 ||
        line.Wides < 0 || line.NoBalls < 0;
}
