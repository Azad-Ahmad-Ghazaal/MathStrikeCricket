using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Builds a playable-form preview from a verified historical scorecard.
/// The preview represents the chase at its recorded final state, not an invented
/// mid-innings snapshot.
/// </summary>
public static class HistoricalScenarioFactory
{
    public static MatchScenario CreateChaseScenario(int levelNumber)
    {
        MatchLevelDefinition level = MatchLevelCatalog.GetLevel(levelNumber);
        HistoricalMatchScorecard scorecard = HistoricalScorecardCatalog.GetByLevel(levelNumber)
            ?? throw new InvalidOperationException($"Level {levelNumber} has no verified player scorecard.");

        int target = scorecard.FirstInningsRuns + 1;
        int inningsOvers = level.Format switch
        {
            CricketFormat.T20I => 20,
            CricketFormat.ODI => 50,
            CricketFormat.Test => 90,
            _ => throw new ArgumentOutOfRangeException(nameof(level.Format))
        };
        int ballsFaced = ParseOversToBalls(scorecard.SecondInningsOvers);
        int inningsBalls = inningsOvers * 6;
        if (ballsFaced > inningsBalls)
            throw new InvalidOperationException("The recorded chase exceeds the format's innings limit.");

        var scenario = new MatchScenario
        {
            LevelNumber = level.LevelNumber,
            MatchTitle = level.MatchTitle,
            Tournament = level.Tournament,
            MatchYear = level.Year,
            BattingTeamName = scorecard.SecondInningsTeam,
            BowlingTeamName = scorecard.FirstInningsTeam,
            InningsOvers = inningsOvers,
            TargetRuns = target,
            CurrentRuns = scorecard.SecondInningsRuns,
            CurrentWickets = scorecard.SecondInningsWickets,
            CompletedOvers = ballsFaced / 6,
            BallsInCurrentOver = ballsFaced % 6,
            HistoricalResult = scorecard.Result,
            FirstInningsRuns = scorecard.FirstInningsRuns,
            FirstInningsWickets = scorecard.FirstInningsWickets,
            FirstInningsExtras = scorecard.FirstInningsExtras,
            SecondInningsExtras = scorecard.SecondInningsExtras,
            FirstInningsOvers = scorecard.FirstInningsOvers,
            FirstInningsBattingScorecard = HistoricalScorecardMapper.MapBatters(scorecard.FirstInningsBatting),
            FirstInningsBowlingScorecard = HistoricalScorecardMapper.MapBowlers(scorecard.FirstInningsBowling),
            BattingScorecard = HistoricalScorecardMapper.MapBatters(scorecard.SecondInningsBatting),
            BowlingScorecard = HistoricalScorecardMapper.MapBowlers(scorecard.SecondInningsBowling),
            ShotRequirements =
            [
                new(QuestionShotType.Single, 0, 0),
                new(QuestionShotType.Double, 0, 0),
                new(QuestionShotType.Four, 0, 0),
                new(QuestionShotType.Six, 0, 0)
            ],
            Questions = new QuestionChallengeSettings
            {
                BasicQuestionCount = 15,
                AdvancedQuestionCount = 15,
                SecondsPerQuestion = 30,
                Subjects = [MathSubject.Mixed]
            }
        };

        scenario.Validate();
        return scenario;
    }

    private static int ParseOversToBalls(string overs)
    {
        string[] parts = overs.Split('.');
        if (parts.Length != 2 ||
            !int.TryParse(parts[0], out int completeOvers) ||
            !int.TryParse(parts[1], out int balls) ||
            completeOvers < 0 || balls is < 0 or > 5)
            throw new InvalidOperationException($"Invalid cricket overs value: {overs}.");

        return completeOvers * 6 + balls;
    }
}
