namespace MathStrikeCricket.Models;

/// <summary>
/// One multiple-choice academic question. Academic difficulty and cricket shot value
/// are independent: an Advanced question may still be a SINGLE QUESTION.
/// </summary>
public sealed class MathQuestion
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Prompt { get; init; } = string.Empty;
    public IReadOnlyList<string> Options { get; init; } = [];
    public int CorrectOptionIndex { get; init; }
    public MathSubject Subject { get; init; }
    public QuestionDifficulty Difficulty { get; init; }
    public QuestionShotType ShotType { get; init; }

    /// <summary>Runs awarded when this question is answered correctly.</summary>
    public int RunsOnCorrectAnswer => ShotType switch
    {
        QuestionShotType.Single => 1,
        QuestionShotType.Double => 2,
        QuestionShotType.Four => 4,
        QuestionShotType.Six => 6,
        _ => 0
    };

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id))
            throw new InvalidOperationException("Question ID is required.");
        if (string.IsNullOrWhiteSpace(Prompt))
            throw new InvalidOperationException("Question text is required.");
        if (Options.Count != 4 || Options.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("Every MCQ must contain exactly four non-empty options.");
        if (CorrectOptionIndex is < 0 or >= 4)
            throw new InvalidOperationException("Correct option index must be between 0 and 3.");
    }

    public bool IsCorrect(int selectedOptionIndex) =>
        selectedOptionIndex == CorrectOptionIndex;
}