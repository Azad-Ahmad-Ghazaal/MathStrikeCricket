namespace MathStrikeCricket.Models;

/// <summary>Defines when a campaign match asks the player to solve a batting or bowling task.</summary>
public sealed class MatchChallengePlan
{
    public int LevelNumber { get; init; }
    public string MatchTitle { get; init; } = string.Empty;
    public int InningsOvers { get; init; }
    public IReadOnlyList<MatchChallengeStage> Stages { get; init; } = [];

    public void Validate()
    {
        if (LevelNumber < 1 || string.IsNullOrWhiteSpace(MatchTitle) || InningsOvers < 1)
            throw new InvalidOperationException("A challenge plan needs a level, title and valid innings length.");
        if (Stages.Count == 0)
            throw new InvalidOperationException("A challenge plan must contain at least one stage.");
        foreach (MatchChallengeStage stage in Stages)
            stage.Validate(InningsOvers);
        if (!Stages.OrderBy(stage => stage.Order).Select(stage => stage.Order)
                .SequenceEqual(Stages.Select(stage => stage.Order)))
            throw new InvalidOperationException("Challenge stages must be stored in ascending order.");
    }
}

/// <summary>A single active-task or auto-simulation section inside a match.</summary>
public sealed class MatchChallengeStage
{
    public int Order { get; init; }
    public int InningsNumber { get; init; }
    public ChallengeStageAction Action { get; init; }
    public ChallengePerspective? Perspective { get; init; }
    public int? StartAfterWicketsLost { get; init; }
    public int? StartAfterLegalBalls { get; init; }
    public int? EndAfterWicketsLost { get; init; }
    public int? EndAfterLegalBalls { get; init; }
    public int? StartWhenBallsRemainingAtMost { get; init; }
    public int? StartWhenRunsRequiredAtMost { get; init; }
    public string Description { get; init; } = string.Empty;

    public void Validate(int inningsOvers)
    {
        if (Order < 1 || InningsNumber is < 1 or > 2 || string.IsNullOrWhiteSpace(Description))
            throw new InvalidOperationException("A challenge stage has invalid ordering, innings or description.");
        if (Action == ChallengeStageAction.AskQuestion && Perspective is null)
            throw new InvalidOperationException("An active challenge stage needs a batting or bowling perspective.");
        if (Action == ChallengeStageAction.AutoSimulate && Perspective is not null)
            throw new InvalidOperationException("An auto-simulation stage cannot have a player perspective.");
        if (StartAfterWicketsLost is < 0 or > 10 ||
            StartAfterLegalBalls is < 0 or > inningsOvers * 6 ||
            EndAfterWicketsLost is < 0 or > 10 ||
            EndAfterLegalBalls is < 0 or > inningsOvers * 6 ||
            StartWhenBallsRemainingAtMost is < 0 or > inningsOvers * 6 ||
            StartWhenRunsRequiredAtMost is < 0)
            throw new InvalidOperationException("A challenge stage contains an invalid match trigger.");
    }
}

public enum ChallengeStageAction
{
    AskQuestion,
    AutoSimulate
}

/// <summary>Current section of a scheduled match, as determined from its live innings state.</summary>
public enum ChallengeStageStatus
{
    ActiveChallenge,
    AutoSimulation,
    MatchComplete
}

public sealed record ChallengeStageDecision(
    ChallengeStageStatus Status,
    MatchChallengeStage? Stage);
