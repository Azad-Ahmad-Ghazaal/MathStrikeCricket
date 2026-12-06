using MathStrikeCricket.Models;
using MathStrikeCricket.Services;
using Xunit;

namespace MathStrikeCricket.Tests;

/// <summary>
/// Regression tests for innings totals, player figures, and delivery rules.
/// These tests exercise the same service classes used by the WinForms game.
/// </summary>
public sealed class ScoringRulesTests
{
    private static Player NewPlayer(string name, string role = "All-rounder") =>
        new(name, role, 75);

    private static IReadOnlyList<Player> CreateBattingOrder() =>
        Enumerable.Range(1, 11)
            .Select(index => NewPlayer($"Batter {index}", index <= 2 ? "Batter" : "All-rounder"))
            .ToArray();

    [Fact]
    public void NoBall_AddsPenaltyAndBatRuns_WithoutUsingLegalBall()
    {
        var match = new MatchEngine(2);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2);

        match.AddNoBall(2);
        scorecard.RecordNoBall(2);

        Assert.Equal(3, match.Runs);
        Assert.Equal(1, match.NoBalls);
        Assert.Equal(0, match.LegalBalls);
        Assert.Equal(3, scorecard.TotalRuns);
        Assert.Equal(2, scorecard.TotalBatRuns);
        Assert.Equal(1, scorecard.TotalExtras);
        Assert.Equal(1, scorecard.Batters[0].BallsFaced);
        Assert.Equal(2, scorecard.Batters[0].Runs);
        Assert.Equal(0, scorecard.LegalBallsBowled);
        Assert.Equal(3, scorecard.Bowlers[0].RunsConceded);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void Wide_AddsTeamAndBowlerExtras_ButNotBatterRunsOrBalls()
    {
        var match = new MatchEngine(2);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2);

        match.AddWide();
        scorecard.RecordWide();

        Assert.Equal(1, match.Runs);
        Assert.Equal(1, match.Wides);
        Assert.Equal(0, match.LegalBalls);
        Assert.Equal(1, scorecard.TotalRuns);
        Assert.Equal(0, scorecard.TotalBatRuns);
        Assert.Equal(1, scorecard.TotalExtras);
        Assert.Equal(0, scorecard.Batters[0].BallsFaced);
        Assert.Equal(1, scorecard.Bowlers[0].RunsConceded);
        Assert.Equal(0, scorecard.LegalBallsBowled);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void SixLegalDeliveries_CompleteOver_AndChangeBowler()
    {
        var firstBowler = NewPlayer("Bowler 1");
        var secondBowler = NewPlayer("Bowler 2");
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { firstBowler, secondBowler },
            2);

        for (int ball = 0; ball < 6; ball++)
            scorecard.RecordDotBall();

        Assert.Equal(6, scorecard.LegalBallsBowled);
        Assert.Equal("1.0", scorecard.Bowlers[0].OversText);
        Assert.Same(secondBowler, scorecard.CurrentBowler?.Player);
        Assert.Equal(6, scorecard.Batters[0].BallsFaced);
    }

    [Fact]
    public void OddRuns_ChangeStrike()
    {
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1") },
            1);
        var openingStriker = scorecard.Striker;
        var openingNonStriker = scorecard.NonStriker;

        scorecard.RecordRuns(1);

        Assert.Same(openingNonStriker, scorecard.Striker);
        Assert.Same(openingStriker, scorecard.NonStriker);
    }

    [Fact]
    public void Wicket_DismissesStriker_AndBringsNextBatter()
    {
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1") },
            1);
        var dismissedBatter = scorecard.Striker;
        var nonStriker = scorecard.NonStriker;

        scorecard.RecordWicket();

        Assert.True(dismissedBatter!.IsOut);
        Assert.Equal(1, scorecard.WicketsLost);
        Assert.Equal("bowled", dismissedBatter.Dismissal);
        Assert.Same(nonStriker, scorecard.NonStriker);
        Assert.Equal("Batter 3", scorecard.Striker?.Player.Name);
        Assert.Equal(1, scorecard.LegalBallsBowled);
        Assert.Equal(1, scorecard.Bowlers[0].Wickets);
    }

    [Fact]
    public void NoBallAndWideExtras_ReconcileWithEngineAfterLegalDelivery()
    {
        var match = new MatchEngine(2);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2);

        match.AddNoBall(2);
        scorecard.RecordNoBall(2);
        match.AddWide();
        scorecard.RecordWide();
        match.AddDotBall();
        scorecard.RecordDotBall();

        Assert.Equal(4, match.Runs);
        Assert.Equal(2, match.Extras);
        Assert.Equal(1, match.LegalBalls);
        Assert.Equal(4, scorecard.TotalRuns);
        Assert.Equal(2, scorecard.TotalExtras);
        Assert.Equal(1, scorecard.LegalBallsBowled);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void FreeHit_IsGrantedOnce_AndThenConsumed()
    {
        var rules = new DeliveryRules(1);

        Assert.True(rules.TryRegisterNoBall());
        Assert.True(rules.IsFreeHitPending);
        Assert.Equal(0, rules.NoBallsRemaining);
        Assert.Equal(1, rules.RunsFromNoBalls);

        Assert.True(rules.ConsumeFreeHit());
        Assert.False(rules.IsFreeHitPending);
        Assert.False(rules.ConsumeFreeHit());
        Assert.False(rules.TryRegisterNoBall());
    }

    [Fact]
    public void TenWickets_EndTheInnings_AndScorecardMatchesEngine()
    {
        var match = new MatchEngine(2);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2);

        for (int wicket = 0; wicket < 10; wicket++)
        {
            match.AddWicket();
            scorecard.RecordWicket();
        }

        Assert.True(match.IsComplete);
        Assert.Equal(10, match.Wickets);
        Assert.Equal(10, scorecard.WicketsLost);
        Assert.Equal(10, match.LegalBalls);
        Assert.Equal(10, scorecard.LegalBallsBowled);
        Assert.True(scorecard.Matches(match));
        Assert.Null(scorecard.Striker);
    }

    [Fact]
    public void ReachingChaseTarget_CompletesInnings_AndRejectsFurtherRuns()
    {
        var match = new MatchEngine(5) { Target = 4 };

        match.AddRuns(4);
        match.AddRuns(6);
        match.AddWide();

        Assert.True(match.IsComplete);
        Assert.Equal(4, match.Runs);
        Assert.Equal(1, match.LegalBalls);
        Assert.Equal(0, match.Wides);
        Assert.Equal(29, match.BallsRemaining);
    }

    [Fact]
    public void FastForwardTo_AdvancesScoreAndMatchPositionWithoutReplayingDeliveries()
    {
        var match = new MatchEngine(20, initialRuns: 42, initialWickets: 4, initialLegalBalls: 24);

        match.FastForwardTo(runs: 151, wickets: 7, legalBalls: 120);

        Assert.Equal(151, match.Runs);
        Assert.Equal(7, match.Wickets);
        Assert.Equal(120, match.LegalBalls);
        Assert.Equal("20.0", match.OversText);
        Assert.True(match.IsComplete);
    }

    [Fact]
    public void FastForwardTo_RejectsMovingTheMatchBackwards()
    {
        var match = new MatchEngine(20, initialRuns: 42, initialWickets: 4, initialLegalBalls: 24);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            match.FastForwardTo(runs: 40, wickets: 4, legalBalls: 30));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            match.FastForwardTo(runs: 50, wickets: 3, legalBalls: 30));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            match.FastForwardTo(runs: 50, wickets: 4, legalBalls: 23));
    }

    [Fact]
    public void MatchEngine_StopsAcceptingDeliveriesAfterOversComplete()
    {
        var match = new MatchEngine(1);

        for (int ball = 0; ball < 6; ball++)
            match.AddDotBall();

        match.AddRuns(4);
        match.AddWide();

        Assert.True(match.IsComplete);
        Assert.Equal(6, match.LegalBalls);
        Assert.Equal(0, match.Runs);
        Assert.Equal(0, match.Wides);
        Assert.Equal("1.0", match.OversText);
    }
    [Fact]
    public void TenOverInnings_LimitsEachBowlerToTwoOvers_AndRotatesThroughFiveBowlers()
    {
        var bowlers = Enumerable.Range(1, 5)
            .Select(index => NewPlayer($"Bowler {index}"))
            .ToArray();
        var scorecard = new InningsScorecard(CreateBattingOrder(), bowlers, 10);

        for (int ball = 0; ball < 60; ball++)
            scorecard.RecordDotBall();

        Assert.Equal(60, scorecard.LegalBallsBowled);
        Assert.All(scorecard.Bowlers, figures =>
        {
            Assert.Equal(12, figures.LegalBalls);
            Assert.Equal("2.0", figures.OversText);
        });
        Assert.Equal(5, scorecard.Bowlers.Count);
    }

    [Fact]
    public void TenOverInnings_RejectsFourBowlers_BecauseTheyCannotCompleteTheirQuota()
    {
        var bowlers = Enumerable.Range(1, 4)
            .Select(index => NewPlayer($"Bowler {index}"))
            .ToArray();

        Assert.Throws<ArgumentException>(() =>
            new InningsScorecard(CreateBattingOrder(), bowlers, 10));
    }

    [Fact]
    public void NoBallsAndWides_DoNotUseBowlerOverQuotaOrTriggerRotation()
    {
        var firstBowler = NewPlayer("Bowler 1");
        var secondBowler = NewPlayer("Bowler 2");
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { firstBowler, secondBowler },
            2);

        for (int ball = 0; ball < 5; ball++)
            scorecard.RecordDotBall();

        scorecard.RecordNoBall(1);
        scorecard.RecordWide();

        Assert.Same(firstBowler, scorecard.CurrentBowler?.Player);
        Assert.Equal(5, scorecard.Bowlers[0].LegalBalls);
        Assert.Equal(3, scorecard.Bowlers[0].RunsConceded);
        Assert.Equal(0, scorecard.Bowlers[1].LegalBalls);

        scorecard.RecordDotBall();

        Assert.Same(secondBowler, scorecard.CurrentBowler?.Player);
        Assert.Equal(6, scorecard.Bowlers[0].LegalBalls);
        Assert.Equal("1.0", scorecard.Bowlers[0].OversText);
    }

    [Fact]
    public void MixedDeliveries_KeepBattingBowlingAndTeamTotalsInSync()
    {
        var match = new MatchEngine(4);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            Enumerable.Range(1, 4).Select(index => NewPlayer($"Bowler {index}")).ToArray(),
            4);

        match.AddRuns(1);
        scorecard.RecordRuns(1);

        match.AddNoBall(2);
        scorecard.RecordNoBall(2);

        match.AddWide(2);
        scorecard.RecordWide(2);

        match.AddWicket();
        scorecard.RecordWicket("caught");

        match.AddDotBall();
        scorecard.RecordDotBall();

        Assert.Equal(6, match.Runs);
        Assert.Equal(1, match.Wickets);
        Assert.Equal(3, match.LegalBalls);
        Assert.Equal(1, match.NoBalls);
        Assert.Equal(2, match.Wides);
        Assert.Equal(3, scorecard.TotalBatRuns);
        Assert.Equal(3, scorecard.TotalExtras);
        Assert.Equal(6, scorecard.TotalRuns);
        Assert.Equal(1, scorecard.WicketsLost);
        Assert.Equal(3, scorecard.LegalBallsBowled);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void AllOut_UsesTenBatters_AndFurtherScorecardDeliveriesAreIgnored()
    {
        var match = new MatchEngine(20);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            Enumerable.Range(1, 5).Select(index => NewPlayer($"Bowler {index}")).ToArray(),
            20);

        for (int wicket = 0; wicket < 10; wicket++)
        {
            match.AddWicket();
            scorecard.RecordWicket();
        }

        var runsAfterAllOut = scorecard.TotalRuns;
        var ballsAfterAllOut = scorecard.LegalBallsBowled;
        var wicketsAfterAllOut = scorecard.WicketsLost;

        match.AddRuns(4);
        match.AddWicket();
        scorecard.RecordRuns(4);
        scorecard.RecordWicket();

        Assert.True(match.IsComplete);
        Assert.Equal(11, scorecard.Batters.Count);
        Assert.Equal(10, wicketsAfterAllOut);
        Assert.Equal(runsAfterAllOut, scorecard.TotalRuns);
        Assert.Equal(ballsAfterAllOut, scorecard.LegalBallsBowled);
        Assert.Equal(wicketsAfterAllOut, scorecard.WicketsLost);
        Assert.Null(scorecard.Striker);
        Assert.Null(scorecard.NonStriker);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void BattingOrder_BringsPlayersInSequenceAfterEachWicket()
    {
        var battingOrder = CreateBattingOrder();
        var scorecard = new InningsScorecard(
            battingOrder,
            new[] { NewPlayer("Bowler 1") },
            1);

        for (int wicket = 0; wicket < 3; wicket++)
            scorecard.RecordWicket();

        Assert.Equal("Batter 1", scorecard.Batters[0].Player.Name);
        Assert.Equal("Batter 2", scorecard.Batters[1].Player.Name);
        Assert.Equal("Batter 3", scorecard.Batters[2].Player.Name);
        Assert.Equal("Batter 4", scorecard.Batters[3].Player.Name);
        Assert.Equal("Batter 5", scorecard.Batters[4].Player.Name);
        Assert.Equal("Batter 5", scorecard.Striker?.Player.Name);
        Assert.Equal(3, scorecard.WicketsLost);
    }

    [Theory]
    [InlineData(QuestionShotType.Single, 1)]
    [InlineData(QuestionShotType.Double, 2)]
    [InlineData(QuestionShotType.Four, 4)]
    [InlineData(QuestionShotType.Six, 6)]
    public void CorrectMathAnswer_UsesSelectedShotRuns(QuestionShotType shot, int expectedRuns)
    {
        var rules = new DeliveryRules(2);

        QuestionAttemptResult result = rules.Resolve(QuestionAttemptType.Correct, shot);

        Assert.Equal(expectedRuns, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.False(result.WasFreeHit);
    }

    [Fact]
    public void WrongMathAnswer_ResultsInWicketOnNormalDelivery()
    {
        var rules = new DeliveryRules(1);

        QuestionAttemptResult result =
            rules.Resolve(QuestionAttemptType.Wrong, QuestionShotType.Single);

        Assert.Equal(0, result.RunsScored);
        Assert.True(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.False(result.WasFreeHit);
    }

    [Theory]
    [InlineData(QuestionAttemptType.Skipped)]
    [InlineData(QuestionAttemptType.TimedOut)]
    public void SkippedOrTimedOutQuestion_IsDotBallWithoutWicket(QuestionAttemptType attempt)
    {
        var rules = new DeliveryRules(1);

        QuestionAttemptResult result =
            rules.Resolve(attempt, QuestionShotType.Single);

        Assert.Equal(0, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.False(result.WasFreeHit);
    }

    [Theory]
    [InlineData(QuestionAttemptType.Wrong)]
    [InlineData(QuestionAttemptType.Skipped)]
    [InlineData(QuestionAttemptType.TimedOut)]
    public void FailedFreeHitQuestion_NeverDismissesBatter(QuestionAttemptType attempt)
    {
        var rules = new DeliveryRules(1);
        Assert.True(rules.TryRegisterNoBall());

        QuestionAttemptResult result =
            rules.Resolve(attempt, QuestionShotType.Six);

        Assert.Equal(0, result.RunsScored);
        Assert.False(result.IsWicket);
        Assert.True(result.IsLegalBall);
        Assert.True(result.WasFreeHit);
        Assert.False(rules.IsFreeHitPending);
    }


    [Fact]
    public void OddRunsOnSixthLegalBall_ApplyOverEndRotationAfterRunRotation()
    {
        var battingOrder = CreateBattingOrder();
        var firstBowler = NewPlayer("Bowler 1");
        var secondBowler = NewPlayer("Bowler 2");
        var scorecard = new InningsScorecard(
            battingOrder,
            new[] { firstBowler, secondBowler },
            2);
        var openingStriker = scorecard.Striker;
        var openingNonStriker = scorecard.NonStriker;

        for (int ball = 0; ball < 5; ball++)
            scorecard.RecordDotBall();

        scorecard.RecordRuns(1);

        // The odd run swaps ends, then the end of the over swaps them again.
        Assert.Same(openingStriker, scorecard.Striker);
        Assert.Same(openingNonStriker, scorecard.NonStriker);
        Assert.Same(secondBowler, scorecard.CurrentBowler?.Player);
        Assert.Equal(6, scorecard.LegalBallsBowled);
    }

    [Fact]
    public void WideAndNoBallAfterFiveLegalBalls_DoNotEndOverOrChangeBowler()
    {
        var firstBowler = NewPlayer("Bowler 1");
        var secondBowler = NewPlayer("Bowler 2");
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { firstBowler, secondBowler },
            2);

        for (int ball = 0; ball < 5; ball++)
            scorecard.RecordDotBall();

        scorecard.RecordWide();
        scorecard.RecordNoBall(1);

        Assert.Equal(5, scorecard.LegalBallsBowled);
        Assert.Same(firstBowler, scorecard.CurrentBowler?.Player);

        scorecard.RecordDotBall();

        Assert.Equal(6, scorecard.LegalBallsBowled);
        Assert.Same(secondBowler, scorecard.CurrentBowler?.Player);
        Assert.Equal(2, scorecard.TotalExtras);
        Assert.Equal(6, scorecard.Bowlers[0].LegalBalls);
    }

    [Fact]
    public void InningsSummary_IncludesBattingExtrasAndBowlingFigures()
    {
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2);

        scorecard.RecordRuns(4);
        scorecard.RecordWide();
        scorecard.RecordNoBall(2);
        scorecard.RecordWicket("caught");

        string summary = scorecard.BuildSummary();

        Assert.Contains("INNINGS TOTAL: 8/1", summary);
        Assert.Contains("BATTER RUNS: 6", summary);
        Assert.Contains("Extras: 2", summary);
        Assert.Contains("BOWLING", summary);
        Assert.Contains("Bowler 1", summary);
    }


    [Fact]
    public void Chase_ReachingTargetOnLastAvailableBall_CompletesImmediately()
    {
        var match = new MatchEngine(1) { Target = 2 };

        for (int ball = 0; ball < 5; ball++)
            match.AddDotBall();

        match.AddRuns(2);

        Assert.True(match.IsComplete);
        Assert.Equal(2, match.Runs);
        Assert.Equal(6, match.LegalBalls);
        Assert.Equal(0, match.RunsRequired);
        Assert.Equal(0, match.BallsRemaining);
    }

    [Fact]
    public void Chase_AllOutBeforeTarget_CompletesWithRunsStillRequired()
    {
        var match = new MatchEngine(20) { Target = 150 };

        for (int wicket = 0; wicket < 10; wicket++)
            match.AddWicket();

        Assert.True(match.IsComplete);
        Assert.Equal(10, match.Wickets);
        Assert.Equal(10, match.LegalBalls);
        Assert.Equal(150, match.RunsRequired);
        Assert.Equal(110, match.BallsRemaining);
    }

    [Fact]
    public void Chase_EqualToFirstInningsTotalIsNotAWin()
    {
        const int firstInningsRuns = 125;
        var match = new MatchEngine(20) { Target = firstInningsRuns + 1 };

        match.AddRuns(firstInningsRuns);

        Assert.False(match.IsComplete);
        Assert.Equal(firstInningsRuns, match.Runs);
        Assert.Equal(1, match.RunsRequired);
    }

    [Fact]
    public void InningsLength_IsClampedToSupportedRange()
    {
        Assert.Equal(1, new MatchEngine(0).OversLimit);
        Assert.Equal(90, new MatchEngine(120).OversLimit);
    }


    [Fact]
    public void MatchResult_ChasingSideWinsByRemainingWickets()
    {
        MatchResult result = MatchResultCalculator.Calculate(
            "Team A", "Team B", 150, 151, 3, 151);

        Assert.Equal("Team B won by 7 wicket(s)!", result.Summary);
        Assert.Equal("Team B", result.WinnerLine);
    }

    [Fact]
    public void MatchResult_FirstInningsSideWinsByRunMargin()
    {
        MatchResult result = MatchResultCalculator.Calculate(
            "Team A", "Team B", 150, 120, 8, 151);

        Assert.Equal("Team A won by 30 run(s)!", result.Summary);
        Assert.Equal("Team A", result.WinnerLine);
    }

    [Fact]
    public void MatchResult_EqualScoresAfterCompletedChaseAreATie()
    {
        MatchResult result = MatchResultCalculator.Calculate(
            "Team A", "Team B", 150, 150, 10, 151);

        Assert.Equal("The match is tied!", result.Summary);
        Assert.Equal("TIE", result.WinnerLine);
    }

    [Fact]
    public void MatchResult_ReachingTargetTakesPrecedenceOverEqualFirstInningsScore()
    {
        MatchResult result = MatchResultCalculator.Calculate(
            "Team A", "Team B", 150, 151, 10, 151);

        Assert.Equal("Team B won by 0 wicket(s)!", result.Summary);
        Assert.Equal("Team B", result.WinnerLine);
    }
    [Fact]
    public void AllOut_ClearsBothCreaseSlots_AndIgnoresLateExtras()
    {
        var match = new MatchEngine(20);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            Enumerable.Range(1, 5).Select(index => NewPlayer($"Bowler {index}")).ToArray(),
            20);

        for (int wicket = 0; wicket < 10; wicket++)
        {
            match.AddWicket();
            scorecard.RecordWicket();
        }

        int runsAfterAllOut = scorecard.TotalRuns;
        int extrasAfterAllOut = scorecard.TotalExtras;
        int ballsAfterAllOut = scorecard.LegalBallsBowled;

        match.AddWide();
        match.AddNoBall();
        scorecard.RecordWide();
        scorecard.RecordNoBall();

        Assert.Null(scorecard.Striker);
        Assert.Null(scorecard.NonStriker);
        Assert.Equal(runsAfterAllOut, scorecard.TotalRuns);
        Assert.Equal(extrasAfterAllOut, scorecard.TotalExtras);
        Assert.Equal(ballsAfterAllOut, scorecard.LegalBallsBowled);
        Assert.True(scorecard.Matches(match));
    }


    [Fact]
    public void ChallengeStartingState_InitializesEngineAndScorecardInSync()
    {
        var match = new MatchEngine(20, initialRuns: 159, initialWickets: 9, initialLegalBalls: 114);
        var bowlers = Enumerable.Range(1, 5).Select(index => NewPlayer($"Bowler {index}")).ToArray();
        var scorecard = new InningsScorecard(
            CreateBattingOrder(), bowlers, 20,
            startingRuns: 159, startingWickets: 9, startingLegalBalls: 114);

        Assert.Equal(159, match.Runs);
        Assert.Equal(9, match.Wickets);
        Assert.Equal(6, match.BallsRemaining);
        Assert.Equal("19.0", match.OversText);
        Assert.Equal("Batter 10", scorecard.Striker?.Player.Name);
        Assert.Equal("Batter 11", scorecard.NonStriker?.Player.Name);
        Assert.True(scorecard.Matches(match));

        match.AddRuns(4);
        scorecard.RecordRuns(4);
        Assert.Equal(163, match.Runs);
        Assert.True(scorecard.Matches(match));

        match.AddWicket();
        scorecard.RecordWicket();
        Assert.True(match.IsComplete);
        Assert.Equal(10, match.Wickets);
        Assert.Null(scorecard.Striker);
        Assert.Null(scorecard.NonStriker);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void ChallengeStartingWithEightWickets_AllowsOnlyTwoMoreDismissals()
    {
        var match = new MatchEngine(2, initialRuns: 80, initialWickets: 8, initialLegalBalls: 6);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { NewPlayer("Bowler 1"), NewPlayer("Bowler 2") },
            2, startingRuns: 80, startingWickets: 8, startingLegalBalls: 6);

        Assert.Equal("Batter 9", scorecard.Striker?.Player.Name);
        Assert.Equal("Batter 10", scorecard.NonStriker?.Player.Name);

        match.AddWicket();
        scorecard.RecordWicket();
        Assert.Equal(9, match.Wickets);
        Assert.Equal("Batter 11", scorecard.Striker?.Player.Name);
        Assert.True(scorecard.Matches(match));

        match.AddWicket();
        scorecard.RecordWicket();
        Assert.Equal(10, match.Wickets);
        Assert.Null(scorecard.Striker);
        Assert.Null(scorecard.NonStriker);
        Assert.True(scorecard.Matches(match));
    }

    [Fact]
    public void ChallengeBeginningAtNineteenOvers_ChangesBowlerAfterSixMoreLegalBalls()
    {
        var firstBowler = NewPlayer("Bowler 1");
        var secondBowler = NewPlayer("Bowler 2");
        var match = new MatchEngine(20, initialRuns: 159, initialWickets: 9, initialLegalBalls: 114);
        var scorecard = new InningsScorecard(
            CreateBattingOrder(),
            new[] { firstBowler, secondBowler, NewPlayer("Bowler 3"), NewPlayer("Bowler 4"), NewPlayer("Bowler 5") },
            20, startingRuns: 159, startingWickets: 9, startingLegalBalls: 114);

        for (int ball = 0; ball < 6; ball++)
        {
            match.AddDotBall();
            scorecard.RecordDotBall();
        }

        Assert.Equal("20.0", match.OversText);
        Assert.Equal(0, match.BallsRemaining);
        Assert.Same(secondBowler, scorecard.CurrentBowler?.Player);
        Assert.True(scorecard.Matches(match));
    }


    [Fact]
    public void LevelElevenLatePressureCheckpoint_LeavesEighteenBallsAndAtMostTwentyFourRuns()
    {
        const int target = 152;
        var match = new MatchEngine(20, initialRuns: 12, initialWickets: 0, initialLegalBalls: 12)
        {
            Target = target
        };

        int pressureScore = Math.Max(match.Runs, target - 24);
        match.FastForwardTo(
            Math.Min(target - 1, pressureScore),
            Math.Max(match.Wickets, 2),
            102);

        Assert.Equal(128, match.Runs);
        Assert.Equal(2, match.Wickets);
        Assert.Equal(102, match.LegalBalls);
        Assert.Equal(18, match.BallsRemaining);
        Assert.Equal(24, match.RunsRequired);
        Assert.False(match.IsComplete);
    }

    [Fact]
    public void LevelElevenFirstInningsCheckpoint_PreservesBetterPlayerPerformance()
    {
        var match = new MatchEngine(20, initialRuns: 164, initialWickets: 5, initialLegalBalls: 48);

        match.FastForwardTo(
            Math.Max(match.Runs, 151),
            Math.Max(match.Wickets, 7),
            120);

        Assert.Equal(164, match.Runs);
        Assert.Equal(7, match.Wickets);
        Assert.Equal(120, match.LegalBalls);
        Assert.True(match.IsComplete);
    }

}
