namespace MathStrikeCricket.Models;

/// <summary>
/// Describes a pre-built cricket situation used as one of the game's ten challenge levels.
/// It is deliberately separate from the WinForms controls so scenarios can be tested and edited as data.
/// </summary>
public sealed class MatchScenario
{
    public int LevelNumber { get; init; }
    public string MatchTitle { get; init; } = string.Empty;
    public string Tournament { get; init; } = string.Empty;
    public int MatchYear { get; init; }
    public string BattingTeamName { get; init; } = string.Empty;
    public string BowlingTeamName { get; init; } = string.Empty;
    public int InningsOvers { get; init; }
    public int TargetRuns { get; init; }
    public int CurrentRuns { get; init; }
    public int CurrentWickets { get; init; }
    public int CompletedOvers { get; init; }
    public int BallsInCurrentOver { get; init; }
    public int RequiredFours { get; init; }
    public int RequiredSixes { get; init; }
    public int RequiredSingles { get; init; }
    public int RequiredDoubles { get; init; }
    public int NoBallChances { get; init; }
    public IReadOnlyList<ShotRequirement> ShotRequirements { get; init; } = [];
    public QuestionChallengeSettings Questions { get; init; } = new();

    public int RunsRequired => Math.Max(0, TargetRuns - CurrentRuns);
    public int WicketsRemaining => Math.Max(0, 10 - CurrentWickets);
    public int BallsRemaining => Math.Max(0, InningsOvers * 6 - (CompletedOvers * 6 + BallsInCurrentOver));
    public double RequiredRunRate => BallsRemaining == 0 ? 0 : RunsRequired * 6.0 / BallsRemaining;

    /// <summary>Validates scenario data before the level is shown to the player.</summary>
    public void Validate()
    {
        if (LevelNumber is < 1 or > 10)
            throw new InvalidOperationException("Scenario level must be between 1 and 10.");
        if (string.IsNullOrWhiteSpace(MatchTitle) ||
            string.IsNullOrWhiteSpace(BattingTeamName) ||
            string.IsNullOrWhiteSpace(BowlingTeamName))
            throw new InvalidOperationException("Match title and both team names are required.");
        if (InningsOvers < 1 || TargetRuns < 1)
            throw new InvalidOperationException("Innings overs and target must be positive.");
        if (CurrentRuns < 0 || CurrentWickets is < 0 or > 10)
            throw new InvalidOperationException("Current score or wicket count is invalid.");
        if (CompletedOvers < 0 || BallsInCurrentOver is < 0 or > 5 ||
            CompletedOvers * 6 + BallsInCurrentOver > InningsOvers * 6)
            throw new InvalidOperationException("The current over position is invalid.");
        if (NoBallChances < 0)
            throw new InvalidOperationException("No-ball chances cannot be negative.");

        Questions.Validate();

        int availableShotQuestions = ShotRequirements.Sum(item => item.AvailableQuestions);
        if (availableShotQuestions > Questions.TotalQuestions)
            throw new InvalidOperationException("Shot-specific question chances cannot exceed the total question count.");
    }
}
