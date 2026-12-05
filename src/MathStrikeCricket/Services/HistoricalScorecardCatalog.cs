using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Contains only headline innings totals checked against official PCB scorecards
/// and independently cross-checked against BCCI/Cricbuzz match centres.
/// </summary>
public static class HistoricalScorecardCatalog
{
    private static readonly IReadOnlyList<HistoricalMatchScorecard> Scorecards =
    [
        new()
        {
            LevelNumber = 1,
            FirstInningsTeam = "India",
            FirstInningsRuns = 157,
            FirstInningsWickets = 5,
            FirstInningsOvers = "20.0",
            SecondInningsTeam = "Pakistan",
            SecondInningsRuns = 152,
            SecondInningsWickets = 10,
            SecondInningsOvers = "19.3",
            Result = "India won by 5 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-twenty20-world-championship-200708/match/13116.html",
            CrossCheckUrl = "https://www.bcci.tv/matches/b0573794-aba6-4960-8a83-d8b7579d723b/india-vs-pakistan/match-details"
        },
        new()
        {
            LevelNumber = 3,
            FirstInningsTeam = "Pakistan",
            FirstInningsRuns = 338,
            FirstInningsWickets = 4,
            FirstInningsOvers = "50.0",
            SecondInningsTeam = "India",
            SecondInningsRuns = 158,
            SecondInningsWickets = 10,
            SecondInningsOvers = "30.3",
            Result = "Pakistan won by 180 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/match_detail.php?match_id=30189",
            CrossCheckUrl = "https://www.bcci.tv/matches/428b4d6b-f841-49e0-a27b-99a679e058b5/india-vs-pakistan/match-details"
        }
    ];

    public static IReadOnlyList<HistoricalMatchScorecard> GetVerifiedScorecards()
    {
        foreach (HistoricalMatchScorecard scorecard in Scorecards)
            scorecard.Validate();

        return Scorecards;
    }

    public static HistoricalMatchScorecard? GetByLevel(int levelNumber) =>
        GetVerifiedScorecards().SingleOrDefault(scorecard => scorecard.LevelNumber == levelNumber);
}
