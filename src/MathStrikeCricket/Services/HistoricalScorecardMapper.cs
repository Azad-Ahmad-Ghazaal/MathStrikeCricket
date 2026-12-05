using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Converts verified historical scorecard rows into the form's display model.</summary>
public static class HistoricalScorecardMapper
{
    public static IReadOnlyList<ScenarioPlayerLine> MapBatters(
        IEnumerable<HistoricalBatterLine> batters)
    {
        ArgumentNullException.ThrowIfNull(batters);
        return batters.Select(batter => new ScenarioPlayerLine
        {
            PlayerName = batter.PlayerName,
            Role = "Batter",
            Runs = batter.Runs,
            Balls = batter.Balls,
            Fours = batter.Fours,
            Sixes = batter.Sixes,
            IsOut = !batter.NotOut,
            Dismissal = batter.Dismissal
        }).ToList();
    }

    public static IReadOnlyList<ScenarioPlayerLine> MapBowlers(
        IEnumerable<HistoricalBowlerLine> bowlers)
    {
        ArgumentNullException.ThrowIfNull(bowlers);
        return bowlers.Select(bowler => new ScenarioPlayerLine
        {
            PlayerName = bowler.PlayerName,
            Role = "Bowler",
            OversInBalls = bowler.OversInBalls,
            RunsConceded = bowler.RunsConceded,
            Maidens = bowler.Maidens,
            Wides = bowler.Wides,
            NoBalls = bowler.NoBalls,
            Wickets = bowler.Wickets
        }).ToList();
    }
}
