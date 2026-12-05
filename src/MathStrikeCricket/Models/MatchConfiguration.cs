namespace MathStrikeCricket.Models;

/// <summary>
/// Stores match settings, selected squads, and the scenario/challenge selected for a level.
/// UI forms collect these values; match services enforce the rules that use them.
/// </summary>
public sealed class MatchConfiguration
{
    public Team? TeamA { get; set; }
    public Team? TeamB { get; set; }
    public List<Player> PlayingXIA { get; set; } = [];
    public List<Player> PlayingXIB { get; set; } = [];
    public Player? CaptainA { get; set; }
    public Player? WicketkeeperA { get; set; }
    public Player? CaptainB { get; set; }
    public Player? WicketkeeperB { get; set; }
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public int OversPerInnings { get; set; } = 20;
    public int QuestionTimeSeconds { get; set; } = 30;
    public int BattingPowerplayOvers { get; set; } = 6;
    public int BowlingPowerplayOvers { get; set; } = 4;
    public string QuestionTopic { get; set; } = "Mixed";

    /// <summary>The preset match situation selected from the ten-level campaign.</summary>
    public MatchScenario? Scenario { get; set; }

    /// <summary>Academic subject mix, question count, and calculated time allowance.</summary>
    public QuestionChallengeSettings? ChallengeSettings { get; set; }
}
