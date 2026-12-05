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
        int ballsFaced = ParseOversToBalls(scorecard.SecondInningsOvers);
        int inningsBalls = 20 * 6;
        if (ballsFaced > inningsBalls)
            throw new InvalidOperationException("The recorded chase exceeds the T20 innings limit.");

        var scenario = new MatchScenario
        {
            LevelNumber = level.LevelNumber,
            MatchTitle = level.MatchTitle,
            Tournament = level.Tournament,
            MatchYear = level.Year,
            BattingTeamName = scorecard.SecondInningsTeam,
            BowlingTeamName = scorecard.FirstInningsTeam,
            InningsOvers = 20,
            TargetRuns = target,
            CurrentRuns = scorecard.SecondInningsRuns,
            CurrentWickets = scorecard.SecondInningsWickets,
            CompletedOvers = ballsFaced / 6,
            BallsInCurrentOver = ballsFaced % 6,
            HistoricalResult = scorecard.Result,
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
