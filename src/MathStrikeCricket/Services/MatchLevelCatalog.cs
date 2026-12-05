using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Provides the selected historical match themes for the campaign.
/// This catalogue stores only match identity; it deliberately does not invent
/// scorecards, batting figures, bowling figures or modern player rosters.
/// </summary>
public static class MatchLevelCatalog
{
    private static readonly IReadOnlyList<MatchLevelDefinition> Levels =
    [
        new()
        {
            LevelNumber = 1,
            MatchTitle = "T20 World Cup Final",
            Tournament = "ICC Men's T20 World Cup",
            Year = 2007,
            Format = CricketFormat.T20I,
            TeamA = "India",
            TeamB = "Pakistan",
            HistoricalResult = "India won the final",
            ScorecardSource = "https://www.pcb.com.pk/icc-twenty20-world-championship-200708/match/13116.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 2,
            MatchTitle = "Asia Cup Final",
            Tournament = "ACC Asia Cup",
            Year = 2025,
            Format = CricketFormat.T20I,
            TeamA = "India",
            TeamB = "Pakistan",
            HistoricalResult = "Final match identity recorded; scorecard verification pending"
        },
        new()
        {
            LevelNumber = 3,
            MatchTitle = "Champions Trophy Final",
            Tournament = "ICC Champions Trophy",
            Year = 2017,
            Format = CricketFormat.ODI,
            TeamA = "Pakistan",
            TeamB = "India",
            HistoricalResult = "Pakistan won the final",
            ScorecardSource = "https://www.pcb.com.pk/match_detail.php?match_id=30189",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 4,
            MatchTitle = "Cricket World Cup Final",
            Tournament = "ICC Men's Cricket World Cup",
            Year = 1992,
            Format = CricketFormat.ODI,
            TeamA = "Pakistan",
            TeamB = "England",
            HistoricalResult = "Pakistan won the final",
            ScorecardSource = "https://www.pcb.com.pk/benson-and-hedges-world-cup-199192/match/4684.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 5,
            MatchTitle = "Cricket World Cup Final",
            Tournament = "ICC Men's Cricket World Cup",
            Year = 2011,
            Format = CricketFormat.ODI,
            TeamA = "India",
            TeamB = "Sri Lanka",
            HistoricalResult = "India won by 6 wickets",
            ScorecardSource = "https://www.pcb.com.pk/icc-world-cup-201011/match/27970.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 6,
            MatchTitle = "T20 World Cup Final",
            Tournament = "ICC Men's T20 World Cup",
            Year = 2024,
            Format = CricketFormat.T20I,
            TeamA = "India",
            TeamB = "South Africa",
            HistoricalResult = "India won by 7 runs",
            ScorecardSource = "https://www.bcci.tv/matches/0aaa903c-1b4e-4647-b739-bdfa695798f4/south-africa-vs-india/scorecard",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 7,
            MatchTitle = "Champions Trophy Final",
            Tournament = "ICC Champions Trophy",
            Year = 2025,
            Format = CricketFormat.ODI,
            TeamA = "India",
            TeamB = "New Zealand",
            HistoricalResult = "India won by 4 wickets",
            ScorecardSource = "https://www.icc-cricket.com/tournaments/champions-trophy-2025/matches/255197/india-vs-new-zealand?appview=true",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 8,
            MatchTitle = "Asia Cup Final",
            Tournament = "ACC Asia Cup",
            Year = 2022,
            Format = CricketFormat.T20I,
            TeamA = "Sri Lanka",
            TeamB = "Pakistan",
            HistoricalResult = "Sri Lanka won by 23 runs",
            ScorecardSource = "https://www.pcb.com.pk/asia-cup-2022/match/34029.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 9,
            MatchTitle = "Cricket World Cup Final",
            Tournament = "ICC Men's Cricket World Cup",
            Year = 2023,
            Format = CricketFormat.ODI,
            TeamA = "Australia",
            TeamB = "India",
            HistoricalResult = "Australia won by 6 wickets",
            ScorecardSource = "https://www.pcb.com.pk/icc-world-cup-2023/match/34931.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 10,
            MatchTitle = "Asia Cup Final",
            Tournament = "ACC Asia Cup",
            Year = 2023,
            Format = CricketFormat.ODI,
            TeamA = "India",
            TeamB = "Sri Lanka",
            HistoricalResult = "India won by 10 wickets",
            ScorecardSource = "https://www.pcb.com.pk/asia-cup-2023/match/34660.html",
            ScorecardVerified = true
        },
        new()
        {
            LevelNumber = 11,
            MatchTitle = "Super 12 Group 2 Match",
            Tournament = "ICC Men's T20 World Cup",
            Year = 2021,
            Format = CricketFormat.T20I,
            TeamA = "India",
            TeamB = "Pakistan",
            HistoricalResult = "Pakistan won by 10 wickets",
            ScorecardSource = "https://www.pcb.com.pk/icc-mens-t20-world-cup-202122/match/33528.html",
            ScorecardVerified = true
        }
    ];

    public static IReadOnlyList<MatchLevelDefinition> GetLevels()
    {
        foreach (MatchLevelDefinition level in Levels)
            level.Validate();

        return Levels;
    }

    public static MatchLevelDefinition GetLevel(int levelNumber) =>
        GetLevels().Single(level => level.LevelNumber == levelNumber);
}