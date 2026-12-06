using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Ten achievable preset challenges: five batting and five bowling.</summary>
public static class ChallengeSituationCatalog
{
    // Runs, wickets, overs bowled, balls in over, target, player perspective.
    // Bowling levels represent an opponent chasing the player's defended total.
    private static readonly IReadOnlyDictionary<int, (int Runs, int Wickets, int Overs, int Balls, int Target, ChallengePerspective Perspective)> Situations =
        new Dictionary<int, (int, int, int, int, int, ChallengePerspective)>
        {
            [1] = (35, 0, 5, 0, 160, ChallengePerspective.Batting),
            [2] = (120, 2, 16, 0, 160, ChallengePerspective.Bowling),
            [3] = (180, 2, 30, 0, 270, ChallengePerspective.Batting),
            [4] = (220, 4, 38, 0, 285, ChallengePerspective.Bowling),
            [5] = (140, 4, 30, 0, 250, ChallengePerspective.Batting),
            [6] = (150, 5, 16, 0, 180, ChallengePerspective.Bowling),
            [7] = (170, 6, 40, 0, 240, ChallengePerspective.Batting),
            [8] = (115, 7, 16, 0, 145, ChallengePerspective.Bowling),
            [9] = (190, 8, 40, 0, 250, ChallengePerspective.Batting),
            [11] = (135, 9, 18, 0, 155, ChallengePerspective.Bowling)
        };

    /// <summary>Creates a playable challenge using the fixture's match format.</summary>
    public static ChallengeSituation GetForLevel(int levelNumber)
    {
        MatchLevelDefinition level = MatchLevelCatalog.GetLevel(levelNumber);
        if (!Situations.TryGetValue(levelNumber, out var state))
            throw new InvalidOperationException($"Level {levelNumber} has no challenge situation.");

        int inningsOvers = level.Format switch
        {
            CricketFormat.T20I => 20,
            CricketFormat.ODI => 50,
            CricketFormat.Test => 90,
            _ => throw new ArgumentOutOfRangeException(nameof(level.Format))
        };

        var situation = new ChallengeSituation
        {
            LevelNumber = level.LevelNumber,
            Title = $"{level.Year} • {level.MatchTitle}",
            BattingTeam = level.TeamA,
            BowlingTeam = level.TeamB,
            InningsOvers = inningsOvers,
            CurrentRuns = state.Runs,
            WicketsLost = state.Wickets,
            BallsBowled = state.Overs * 6 + state.Balls,
            Target = state.Target,
            Perspective = state.Perspective
        };
        situation.Validate();
        return situation;
    }

    /// <summary>Returns campaign situations in level order.</summary>
    public static IReadOnlyList<ChallengeSituation> GetAll() =>
        MatchLevelCatalog.GetLevels().OrderBy(level => level.LevelNumber)
            .Select(level => GetForLevel(level.LevelNumber)).ToList();
}