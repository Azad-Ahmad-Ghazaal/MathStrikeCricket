namespace MathStrikeCricket.Models;

/// <summary>
/// Stores how many scoring shots the level requires and how many chances it provides.
/// Extra chances let the player miss one or two boundary questions without failing immediately.
/// </summary>
public sealed class ShotRequirement
{
    public QuestionShotType ShotType { get; }
    public int RequiredCount { get; }
    public int AvailableQuestions { get; }

    public int ExtraChances => Math.Max(0, AvailableQuestions - RequiredCount);

    public ShotRequirement(QuestionShotType shotType, int requiredCount, int availableQuestions)
    {
        if (requiredCount < 0)
            throw new ArgumentOutOfRangeException(nameof(requiredCount));
        if (availableQuestions < requiredCount)
            throw new ArgumentException("Available questions cannot be fewer than the required shots.");

        ShotType = shotType;
        RequiredCount = requiredCount;
        AvailableQuestions = availableQuestions;
    }
}
