using MathStrikeCricket.Models;
using MathStrikeCricket.Services;
using Xunit;

namespace MathStrikeCricket.Tests;

public sealed class MatchChallengePlanTests
{
    private static MatchChallengePlan Plan => MatchChallengePlanCatalog.GetForLevel(11);

    [Fact]
    public void LevelEleven_CombinesBowlingOpeningBattingOpeningAndBattingFinish()
    {
        Assert.Collection(Plan.Stages,
            stage => Assert.Equal(ChallengePerspective.Bowling, stage.Perspective),
            stage => Assert.Equal(ChallengeStageAction.AutoSimulate, stage.Action),
            stage => Assert.Equal(ChallengePerspective.Batting, stage.Perspective),
            stage => Assert.Equal(ChallengeStageAction.AutoSimulate, stage.Action),
            stage => Assert.Equal(ChallengePerspective.Batting, stage.Perspective));
    }

    [Fact]
    public void FirstInnings_AsksBowlingTasksUntilFourWickets()
    {
        var beforeFourthWicket = MatchChallengePlanCatalog.Resolve(Plan, 1, 42, 3, 120);
        var atFourthWicket = MatchChallengePlanCatalog.Resolve(Plan, 1, 43, 4, 120);

        Assert.Equal(ChallengeStageStatus.ActiveChallenge, beforeFourthWicket.Status);
        Assert.Equal(ChallengePerspective.Bowling, beforeFourthWicket.Stage!.Perspective);
        Assert.Equal(ChallengeStageStatus.AutoSimulation, atFourthWicket.Status);
        Assert.Equal(ChallengeStageAction.AutoSimulate, atFourthWicket.Stage!.Action);
    }

    [Fact]
    public void SecondInnings_AsksAtStartSkipsMiddleAndReturnsForLatePressure()
    {
        var opening = MatchChallengePlanCatalog.Resolve(Plan, 2, 5, 0, 152);
        var middle = MatchChallengePlanCatalog.Resolve(Plan, 2, 60, 0, 90);
        var late = MatchChallengePlanCatalog.Resolve(Plan, 2, 105, 1, 20);

        Assert.Equal(ChallengePerspective.Batting, opening.Stage!.Perspective);
        Assert.Equal(ChallengeStageStatus.AutoSimulation, middle.Status);
        Assert.Equal(ChallengeStageAction.AutoSimulate, middle.Stage!.Action);
        Assert.Equal(ChallengePerspective.Batting, late.Stage!.Perspective);
    }

    [Fact]
    public void CompletedMatch_ReturnsCompletedStatus()
    {
        var decision = MatchChallengePlanCatalog.Resolve(Plan, 2, 107, 0, 0, inningsComplete: true);
        Assert.Equal(ChallengeStageStatus.MatchComplete, decision.Status);
        Assert.Null(decision.Stage);
    }

    [Fact]
    public void SecondInnings_PhaseBoundariesRequireBothLatePressureConditions()
    {
        var atOpeningEnd = MatchChallengePlanCatalog.Resolve(Plan, 2, 12, 0, 100);
        var oneBallBeforePressure = MatchChallengePlanCatalog.Resolve(Plan, 2, 101, 1, 24);
        var tooManyRunsRequired = MatchChallengePlanCatalog.Resolve(Plan, 2, 102, 1, 25);
        var exactPressureBoundary = MatchChallengePlanCatalog.Resolve(Plan, 2, 102, 1, 24);

        Assert.Equal(ChallengeStageStatus.AutoSimulation, atOpeningEnd.Status);
        Assert.Equal(ChallengeStageStatus.AutoSimulation, oneBallBeforePressure.Status);
        Assert.Equal(ChallengeStageStatus.AutoSimulation, tooManyRunsRequired.Status);
        Assert.Equal(ChallengeStageStatus.ActiveChallenge, exactPressureBoundary.Status);
        Assert.Equal(5, exactPressureBoundary.Stage!.Order);
    }

    [Fact]
    public void FirstInnings_FourthWicketBoundarySwitchesFromQuestionsToSimulation()
    {
        var threeWickets = MatchChallengePlanCatalog.Resolve(Plan, 1, 119, 3, 0);
        var fourWickets = MatchChallengePlanCatalog.Resolve(Plan, 1, 119, 4, 0);

        Assert.Equal(ChallengeStageStatus.ActiveChallenge, threeWickets.Status);
        Assert.Equal(ChallengeStageStatus.AutoSimulation, fourWickets.Status);
        Assert.Equal(2, fourWickets.Stage!.Order);
    }

}
