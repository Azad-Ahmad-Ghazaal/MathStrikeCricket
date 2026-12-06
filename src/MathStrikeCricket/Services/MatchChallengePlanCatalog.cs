using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Campaign-specific task schedules. Matches without a schedule keep their existing challenge format.</summary>
public static class MatchChallengePlanCatalog
{
    private static readonly MatchChallengePlan PakistanIndia2021 = new()
    {
        LevelNumber = 11,
        MatchTitle = "2021 T20 World Cup • India vs Pakistan",
        InningsOvers = 20,
        Stages =
        [
            new MatchChallengeStage
            {
                Order = 1,
                InningsNumber = 1,
                Action = ChallengeStageAction.AskQuestion,
                Perspective = ChallengePerspective.Bowling,
                EndAfterWicketsLost = 4,
                Description = "Pakistan bowling: solve tasks until India's fourth wicket."
            },
            new MatchChallengeStage
            {
                Order = 2,
                InningsNumber = 1,
                Action = ChallengeStageAction.AutoSimulate,
                StartAfterWicketsLost = 4,
                Description = "Fast-forward the remaining India innings."
            },
            new MatchChallengeStage
            {
                Order = 3,
                InningsNumber = 2,
                Action = ChallengeStageAction.AskQuestion,
                Perspective = ChallengePerspective.Batting,
                EndAfterLegalBalls = 12,
                Description = "Pakistan batting: opening-over tasks."
            },
            new MatchChallengeStage
            {
                Order = 4,
                InningsNumber = 2,
                Action = ChallengeStageAction.AutoSimulate,
                StartAfterLegalBalls = 12,
                Description = "Fast-forward the middle of Pakistan's chase."
            },
            new MatchChallengeStage
            {
                Order = 5,
                InningsNumber = 2,
                Action = ChallengeStageAction.AskQuestion,
                Perspective = ChallengePerspective.Batting,
                StartWhenBallsRemainingAtMost = 18,
                StartWhenRunsRequiredAtMost = 24,
                Description = "Pakistan batting: final-over pressure tasks."
            }
        ]
    };

    public static MatchChallengePlan GetForLevel(int levelNumber)
    {
        if (levelNumber != 11)
            throw new InvalidOperationException($"Level {levelNumber} does not have a multi-phase challenge plan.");

        PakistanIndia2021.Validate();
        return PakistanIndia2021;
    }

    /// <summary>Finds the active task or simulation section using current score, wickets and legal balls.</summary>
    public static ChallengeStageDecision Resolve(
        MatchChallengePlan plan,
        int inningsNumber,
        int legalBalls,
        int wicketsLost,
        int runsRequired,
        bool inningsComplete = false)
    {
        ArgumentNullException.ThrowIfNull(plan);
        plan.Validate();

        if (inningsComplete || inningsNumber > 2)
            return new(ChallengeStageStatus.MatchComplete, null);

        if (inningsNumber < 1 || legalBalls < 0 || legalBalls > plan.InningsOvers * 6 ||
            wicketsLost is < 0 or > 10 || runsRequired < 0)
            throw new ArgumentOutOfRangeException(nameof(legalBalls), "The live match state is invalid.");

        int ballsRemaining = plan.InningsOvers * 6 - legalBalls;
        MatchChallengeStage? stage = plan.Stages
            .Where(item => item.InningsNumber == inningsNumber)
            .OrderBy(item => item.Order)
            .LastOrDefault(item => IsEligible(item, legalBalls, wicketsLost, runsRequired, ballsRemaining));

        if (stage is null)
            return new(ChallengeStageStatus.AutoSimulation, null);

        return stage.Action == ChallengeStageAction.AskQuestion
            ? new(ChallengeStageStatus.ActiveChallenge, stage)
            : new(ChallengeStageStatus.AutoSimulation, stage);
    }

    private static bool IsEligible(
        MatchChallengeStage stage,
        int legalBalls,
        int wicketsLost,
        int runsRequired,
        int ballsRemaining)
    {
        if (stage.StartAfterWicketsLost is int startWicketLimit && wicketsLost < startWicketLimit)
            return false;
        if (stage.StartAfterLegalBalls is int startBallLimit && legalBalls < startBallLimit)
            return false;
        if (stage.EndAfterWicketsLost is int wicketLimit && wicketsLost >= wicketLimit)
            return false;
        if (stage.EndAfterLegalBalls is int ballLimit && legalBalls >= ballLimit)
            return false;
        if (stage.StartWhenBallsRemainingAtMost is int ballsLimit && ballsRemaining > ballsLimit)
            return false;
        if (stage.StartWhenRunsRequiredAtMost is int runsLimit && runsRequired > runsLimit)
            return false;
        return true;
    }
}
