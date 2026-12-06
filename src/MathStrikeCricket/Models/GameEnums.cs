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

/// <summary>Identifies the cricket scoring outcome a maths question can unlock.</summary>
public enum QuestionShotType
{
    Single,
    Double,
    Four,
    Six
}

/// <summary>School subject or question bank used to create a maths challenge.</summary>
public enum MathSubject
{
    Mixed,
    Mathematics,
    Physics,
    Mathematics11,
    Mathematics12,
    Algebra,
    Trigonometry,
    PhysicsNumericals
}

/// <summary>Question complexity is separate from the cricket shot value.</summary>
public enum QuestionDifficulty
{
    Basic,
    Advanced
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
