namespace MathStrikeCricket.Models;

/// <summary>Describes how the player interacted with the current maths question.</summary>
public enum QuestionAttemptType
{
    Correct,
    Wrong,
    Skipped,
    TimedOut
}

/// <summary>Outcome returned by the delivery rules after one question attempt.</summary>
public sealed record QuestionAttemptResult(
    QuestionAttemptType AttemptType,
    int RunsScored,
    bool IsWicket,
    bool IsLegalBall,
    bool WasFreeHit,
    string Message);