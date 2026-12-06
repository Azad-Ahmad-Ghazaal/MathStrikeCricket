namespace MathStrikeCricket.Models;

/// <summary>Side controlled by the player in a preset match challenge.</summary>
public enum ChallengePerspective
{
    Batting,
    Bowling
}

/// <summary>A focused, playable chase or defence situation, not a full innings replay.</summary>
public sealed class ChallengeSituation
{
    public int LevelNumber { get; init; }
    public string Title { get; init; } = string.Empty;
    public string BattingTeam { get; init; } = string.Empty;
    public string BowlingTeam { get; init; } = string.Empty;
    public int InningsOvers { get; init; }
    public int CurrentRuns { get; init; }
    public int WicketsLost { get; init; }
    public int BallsBowled { get; init; }
    public int Target { get; init; }
    public ChallengePerspective Perspective { get; init; }

    public int BallsRemaining => Math.Max(0, InningsOvers * 6 - BallsBowled);
    public int RunsRequired => Math.Max(0, Target - CurrentRuns);
    public int WicketsRemaining => Math.Max(0, 10 - WicketsLost);
    public int CompletedOvers => BallsBowled / 6;
    public int BallsInCurrentOver => BallsBowled % 6;
    public double RequiredRunRate => BallsRemaining == 0 ? 0 : RunsRequired * 6.0 / BallsRemaining;

    /// <summary>Rejects impossible or already-finished starting situations.</summary>
    public void Validate()
    {
        if (LevelNumber < 1 || string.IsNullOrWhiteSpace(Title) ||
            string.IsNullOrWhiteSpace(BattingTeam) || string.IsNullOrWhiteSpace(BowlingTeam))
            throw new InvalidOperationException("A challenge needs a level, title and both teams.");
        if (InningsOvers is < 1 or > 90 || Target < 1 || CurrentRuns < 0)
            throw new InvalidOperationException("The innings length, target or score is invalid.");
        if (WicketsLost is < 0 or > 9)
            throw new InvalidOperationException("A starting challenge must leave at least one wicket available.");
        if (BallsBowled < 0 || BallsBowled >= InningsOvers * 6)
            throw new InvalidOperationException("A live challenge must start before the innings ends.");
        if (RunsRequired <= 0)
            throw new InvalidOperationException("The target must still be achievable.");
        if (BattingTeam.Equals(BowlingTeam, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Batting and bowling teams must be different.");
    }
}