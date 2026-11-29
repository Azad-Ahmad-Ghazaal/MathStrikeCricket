using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Result of one attempted batting shot.</summary>
public sealed record ShotOutcome(int Runs, bool IsWicket, string Description);

/// <summary>
/// Resolves shots using the selected shot risk plus the striker's and bowler's skill.
/// Higher batting skill improves scoring chances; higher bowling skill increases danger.
/// </summary>
public static class ShotResolver
{
    public static ShotOutcome Resolve(ShotType shot, BatterScore? batter, BowlerFigures? bowler)
    {
        int battingSkill = batter?.Player.SkillRating ?? 70;
        int bowlingSkill = bowler?.Player.SkillRating ?? 70;
        int skillEdge = Math.Clamp(battingSkill - bowlingSkill, -30, 30);

        int baseWicketChance = shot switch
        {
            ShotType.Defensive => 2,
            ShotType.Normal => 7,
            ShotType.Lofted => 17,
            ShotType.Power => 25,
            _ => 7
        };

        // Skill advantage can reduce or increase the chance of losing the wicket.
        int wicketChance = Math.Clamp(baseWicketChance - skillEdge / 3, 1, 40);
        if (Random.Shared.Next(100) < wicketChance)
            return new ShotOutcome(0, true, $"WICKET! The {shot.ToString().ToLowerInvariant()} shot was too risky.");

        int[] runOptions = shot switch
        {
            ShotType.Defensive => [0, 1, 1, 2],
            ShotType.Normal => [0, 1, 2, 2, 3, 4],
            ShotType.Lofted => [0, 2, 4, 4, 6],
            ShotType.Power => [0, 1, 4, 6, 6, 6],
            _ => [0, 1, 2, 3, 4]
        };

        // Better batters are slightly more likely to find the boundary.
        int selected = Random.Shared.Next(runOptions.Length);
        if (skillEdge >= 12 && selected < runOptions.Length - 1) selected++;
        if (skillEdge <= -12 && selected > 0) selected--;
        int runs = runOptions[selected];
        string description = runs switch
        {
            0 => "Dot ball.",
            4 => "FOUR! Beautiful boundary.",
            6 => "SIX! Out of the ground.",
            _ => $"{runs} run(s)."
        };
        return new ShotOutcome(runs, false, description);
    }
}
