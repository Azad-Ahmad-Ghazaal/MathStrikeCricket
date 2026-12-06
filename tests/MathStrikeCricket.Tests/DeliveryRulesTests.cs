using MathStrikeCricket.Models;
using MathStrikeCricket.Services;
using Xunit;

namespace MathStrikeCricket.Tests;

/// <summary>
/// Regression tests for no-ball, free-hit, and question-attempt delivery rules.
/// These checks keep cricket decisions separate from the WinForms event handlers.
/// </summary>
public sealed class DeliveryRulesTests
{
    [Fact]
    public void Constructor_RejectsNegativeNoBallChances()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeliveryRules(-1));
    }

    [Fact]
    public void NoBall_AddsOnePenaltyAndCreatesFreeHitWithoutUsingAChanceTwice()
    {
        var rules = new DeliveryRules(2);

        Assert.True(rules.TryRegisterNoBall());
        Assert.Equal(1, rules.RunsFromNoBalls);
        Assert.Equal(1, rules.NoBallsRemaining);
        Assert.True(rules.IsFreeHitPending);
        Assert.True(rules.ConsumeFreeHit());
        Assert.False(rules.IsFreeHitPending);
        Assert.False(rules.ConsumeFreeHit());
    }

    [Fact]
    public void NoBall_StopsWhenConfiguredChancesAreExhausted()
    {
        var rules = new DeliveryRules(1);

        Assert.True(rules.TryRegisterNoBall());
        Assert.False(rules.TryRegisterNoBall());
        Assert.Equal(1, rules.RunsFromNoBalls);
        Assert.Equal(0, rules.NoBallsRemaining);
    }

    [Theory]
    [InlineData(QuestionShotType.Single, 1)]
    [InlineData(QuestionShotType.Double, 2)]
    [InlineData(QuestionShotType.Four, 4)]
    [InlineData(QuestionShotType.Six, 6)]
    public void CorrectAnswer_AwardsRunsForSelectedShot(
        QuestionShotType shotType, int expectedRuns)
    {
        var rules = new DeliveryRules(0);

        QuestionAttemptResult result = rules.Resolve(QuestionAttemptType.Correct, shotType);

        Assert.Equal(expectedRuns, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.False(result.WasFreeHit);
    }

    [Theory]
    [InlineData(QuestionAttemptType.Wrong)]
    [InlineData(QuestionAttemptType.Skipped)]
    [InlineData(QuestionAttemptType.TimedOut)]
    public void FailedNormalDelivery_OnlyWrongAnswerIsWicket(QuestionAttemptType attempt)
    {
        var rules = new DeliveryRules(0);

        QuestionAttemptResult result = rules.Resolve(attempt, QuestionShotType.Four);

        Assert.Equal(0, result.RunsScored);
        Assert.Equal(attempt == QuestionAttemptType.Wrong, result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.False(result.WasFreeHit);
    }

    [Theory]
    [InlineData(QuestionAttemptType.Wrong)]
    [InlineData(QuestionAttemptType.Skipped)]
    [InlineData(QuestionAttemptType.TimedOut)]
    public void FailedFreeHit_NeverDismissesBatterAndConsumesFreeHit(QuestionAttemptType attempt)
    {
        var rules = new DeliveryRules(1);
        Assert.True(rules.TryRegisterNoBall());

        QuestionAttemptResult result = rules.Resolve(attempt, QuestionShotType.Six);

        Assert.Equal(0, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.True(result.WasFreeHit);
        Assert.False(rules.IsFreeHitPending);
    }

    [Fact]
    public void CorrectFreeHit_AwardsSelectedRunsAndConsumesFreeHit()
    {
        var rules = new DeliveryRules(1);
        Assert.True(rules.TryRegisterNoBall());

        QuestionAttemptResult result = rules.Resolve(
            QuestionAttemptType.Correct, QuestionShotType.Six);

        Assert.Equal(6, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.WasFreeHit);
        Assert.False(rules.IsFreeHitPending);
    }

    [Fact]
    public void FreeHit_AppliesOnlyToTheNextResolvedQuestion()
    {
        var rules = new DeliveryRules(1);
        Assert.True(rules.TryRegisterNoBall());

        QuestionAttemptResult freeHit = rules.Resolve(
            QuestionAttemptType.Skipped, QuestionShotType.Single);
        QuestionAttemptResult nextBall = rules.Resolve(
            QuestionAttemptType.Wrong, QuestionShotType.Single);

        Assert.True(freeHit.WasFreeHit);
        Assert.False(freeHit.IsWicket);
        Assert.False(nextBall.WasFreeHit);
        Assert.True(nextBall.IsWicket);
    }
}
