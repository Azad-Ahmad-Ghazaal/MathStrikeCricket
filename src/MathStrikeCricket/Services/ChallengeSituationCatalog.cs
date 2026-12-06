using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Supplies the campaign's ten wicket-pressure situations. Each level begins at its
/// own match state, so the player solves the stated chase rather than replaying a full innings.
/// </summary>
public static class ChallengeSituationCatalog
{
    // Levels intentionally cover every starting wicket count from 0 through 9.
    private static readonly IReadOnlyDictionary<int, (int Runs, int Wickets, int OversBowled, int BallsInOver, int Target)> Situations =
        new Dictionary<int, (int, int, int, int, int)>
        {
            [1] = (35, 0, 5, 0, 160),
            [2] = (64, 1, 8, 0, 180),
            [3] = (90, 2, 12, 0, 220),
            [4] = (118, 3, 20, 0, 250),
            [5] = (140, 4, 30, 0, 275),
            [6] = (155, 5, 16, 0, 190),
            [7] = (170, 6, 40, 0, 240),
            [8] = (175, 7, 18, 0, 230),
            [9] = (190, 8, 48, 0, 260),
            [11] = (159, 9, 19, 0, 260)
        };

    /// <summary>Creates the selected level's challenge from its campaign fixture.</summary>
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
            BallsBowled = (state.OversBowled * 6) + state.BallsInOver,
            Target = state.Target
        };

        situation.Validate();
        return situation;
    }

    /// <summary>Returns the campaign situations in the same order as the level catalogue.</summary>
    public static IReadOnlyList<ChallengeSituation> GetAll() =>
        MatchLevelCatalog.GetLevels()
            .OrderBy(level => level.LevelNumber)
            .Select(level => GetForLevel(level.LevelNumber))
            .ToList();
}
