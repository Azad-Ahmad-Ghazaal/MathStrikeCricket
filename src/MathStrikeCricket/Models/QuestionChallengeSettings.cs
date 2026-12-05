namespace MathStrikeCricket.Models;

/// <summary>
/// Defines the academic question mix and the time budget for one match level.
/// The total timer is derived from the number of questions, not entered independently.
/// </summary>
public sealed class QuestionChallengeSettings
{
    public int BasicQuestionCount { get; init; }
    public int AdvancedQuestionCount { get; init; }
    public int SecondsPerQuestion { get; init; } = 30;
    public IReadOnlyList<MathSubject> Subjects { get; init; } = [MathSubject.Mixed];

    public int TotalQuestions => BasicQuestionCount + AdvancedQuestionCount;
    public int TotalTimeSeconds => TotalQuestions * SecondsPerQuestion;

    /// <summary>Checks the agreed 30–100 question range and timer settings.</summary>
    public void Validate()
    {
        if (TotalQuestions is < 30 or > 100)
            throw new InvalidOperationException("A match level must contain between 30 and 100 questions.");
        if (BasicQuestionCount < 0 || AdvancedQuestionCount < 0)
            throw new InvalidOperationException("Question counts cannot be negative.");
        if (SecondsPerQuestion < 1)
            throw new InvalidOperationException("Each question needs at least one second.");
        if (Subjects.Count == 0)
            throw new InvalidOperationException("Select at least one academic subject.");
    }
}
