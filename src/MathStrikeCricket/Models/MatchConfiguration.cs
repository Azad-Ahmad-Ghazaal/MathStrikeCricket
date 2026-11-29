namespace MathStrikeCricket.Models;

/// <summary>
/// Stores all settings selected before the toss.
/// </summary>
public sealed class MatchConfiguration
{
    public Team? TeamA { get; set; }
    public Team? TeamB { get; set; }
    public List<Player> PlayingXIA { get; set; } = [];\n    public List<Player> PlayingXIB { get; set; } = [];
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public int OversPerInnings { get; set; } = 20;
    public int QuestionTimeSeconds { get; set; } = 30;
    public string QuestionTopic { get; set; } = "Mixed";
}
