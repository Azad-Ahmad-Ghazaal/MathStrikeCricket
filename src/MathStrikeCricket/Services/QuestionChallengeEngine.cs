using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Owns the question sequence and tracks how many questions of each shot type
/// have been used. It does not decide whether an answer is correct.
/// </summary>
public sealed class QuestionChallengeEngine
{
    private readonly List<MathQuestion> _questions;
    private readonly Dictionary<QuestionShotType, int> _usedByShot = new();
    private readonly Random _random;

    public int TotalQuestions => _questions.Count;
    public int QuestionsUsed { get; private set; }
    public int QuestionsRemaining => TotalQuestions - QuestionsUsed;
    public bool IsComplete => QuestionsRemaining == 0;

    public QuestionChallengeEngine(IEnumerable<MathQuestion> questions, Random? random = null)
    {
        ArgumentNullException.ThrowIfNull(questions);
        _questions = questions.ToList();
        if (_questions.Count is < 30 or > 100)
            throw new ArgumentException("A challenge must contain between 30 and 100 questions.", nameof(questions));

        foreach (MathQuestion question in _questions)
            question.Validate();

        if (_questions.Select(question => question.Id).Distinct().Count() != _questions.Count)
            throw new ArgumentException("Question IDs must be unique.", nameof(questions));

        _random = random ?? Random.Shared;
        ShuffleQuestions();
    }

    /// <summary>Returns the next unused question for a particular cricket shot.</summary>
    public MathQuestion? GetNextQuestion(QuestionShotType shotType)
    {
        return _questions.FirstOrDefault(question =>
            question.ShotType == shotType && !_usedByShot.ContainsKey(question.Id.GetHashCode()));
    }

    /// <summary>Marks a question as used exactly once.</summary>
    public void MarkUsed(MathQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        MathQuestion? stored = _questions.FirstOrDefault(item => item.Id == question.Id);
        if (stored is null)
            throw new ArgumentException("Question does not belong to this challenge.", nameof(question));

        int key = (int)stored.ShotType;
        int used = _usedByShot.GetValueOrDefault((QuestionShotType)key);
        // Track IDs separately so a question can never be consumed twice.
        if (!_usedQuestionIds.Add(stored.Id))
            throw new InvalidOperationException("This question has already been used.");

        _usedByShot[(QuestionShotType)key] = used + 1;
        QuestionsUsed++;
    }

    private readonly HashSet<string> _usedQuestionIds = [];

    public int UsedFor(QuestionShotType shotType) => _usedByShot.GetValueOrDefault(shotType);

    public int AvailableFor(QuestionShotType shotType) =>
        _questions.Count(question => question.ShotType == shotType && !_usedQuestionIds.Contains(question.Id));

    private void ShuffleQuestions()
    {
        for (int index = _questions.Count - 1; index > 0; index--)
        {
            int swapIndex = _random.Next(index + 1);
            (_questions[index], _questions[swapIndex]) = (_questions[swapIndex], _questions[index]);
        }
    }
}