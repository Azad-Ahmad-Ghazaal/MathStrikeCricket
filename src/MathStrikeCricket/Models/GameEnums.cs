namespace MathStrikeCricket.Models;

/// <summary>Difficulty controls the range and complexity of generated questions.</summary>
public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard,
    Expert
}

/// <summary>Shot choice determines the possible runs and risk of losing a wicket.</summary>
public enum ShotType
{
    Defensive,
    Normal,
    Lofted,
    Power
}

/// <summary>Match state keeps the user interface on the correct stage.</summary>
public enum MatchStage
{
    Setup,
    Toss,
    Playing,
    InningsBreak,
    Finished
}
