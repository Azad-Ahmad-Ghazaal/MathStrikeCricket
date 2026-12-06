using MathStrikeCricket.Models;
using MathStrikeCricket.Services;
using Xunit;

namespace MathStrikeCricket.Tests;

/// <summary>
/// Verifies that a match challenge serves valid MCQs once each and enforces
/// the configured challenge-size rules independently of the WinForms interface.
/// </summary>
public sealed class QuestionChallengeEngineTests
{
    private static MathQuestion CreateQuestion(int index, QuestionShotType shotType) =>
        new()
        {
            Id = $"question-{index}",
            Prompt = $"What is {index} + 1?",
            Options = ["1", "2", "3", "4"],
            CorrectOptionIndex = 0,
            Subject = MathSubject.Algebra,
            Difficulty = QuestionDifficulty.Basic,
            ShotType = shotType
        };

    private static List<MathQuestion> CreateChallenge(int count = 40) =>
        Enumerable.Range(0, count)
            .Select(index => CreateQuestion(index, (QuestionShotType)(index % 4)))
            .ToList();

    [Fact]
    public void Constructor_AcceptsMinimumThirtyQuestions()
    {
        var challenge = new QuestionChallengeEngine(CreateChallenge(30), new Random(7));

        Assert.Equal(30, challenge.TotalQuestions);
        Assert.Equal(30, challenge.QuestionsRemaining);
        Assert.Equal(0, challenge.QuestionsUsed);
        Assert.False(challenge.IsComplete);
    }

    [Theory]
    [InlineData(29)]
    [InlineData(101)]
    public void Constructor_RejectsQuestionCountsOutsideThirtyToOneHundred(int count)
    {
        Assert.Throws<ArgumentException>(() =>
            new QuestionChallengeEngine(CreateChallenge(count), new Random(7)));
    }

    [Fact]
    public void Constructor_RejectsDuplicateQuestionIds()
    {
        List<MathQuestion> questions = CreateChallenge(30);
        questions[1] = CreateQuestion(0, QuestionShotType.Double);

        Assert.Throws<ArgumentException>(() =>
            new QuestionChallengeEngine(questions, new Random(7)));
    }

    [Fact]
    public void GetNextQuestion_ReturnsOnlyQuestionsForRequestedShot()
    {
        var challenge = new QuestionChallengeEngine(CreateChallenge(), new Random(7));

        foreach (QuestionShotType shot in Enum.GetValues<QuestionShotType>())
        {
            MathQuestion? question = challenge.GetNextQuestion(shot);

            Assert.NotNull(question);
            Assert.Equal(shot, question!.ShotType);
        }
    }

    [Fact]
    public void MarkUsed_ConsumesQuestionExactlyOnceAndUpdatesProgress()
    {
        var challenge = new QuestionChallengeEngine(CreateChallenge(), new Random(7));
        MathQuestion question = challenge.GetNextQuestion(QuestionShotType.Four)!;

        challenge.MarkUsed(question);

        Assert.Equal(1, challenge.QuestionsUsed);
        Assert.Equal(39, challenge.QuestionsRemaining);
        Assert.Equal(1, challenge.UsedFor(QuestionShotType.Four));
        Assert.Equal(9, challenge.AvailableFor(QuestionShotType.Four));
        Assert.NotEqual(question.Id,
            challenge.GetNextQuestion(QuestionShotType.Four)!.Id);
        Assert.Throws<InvalidOperationException>(() => challenge.MarkUsed(question));
    }

    [Fact]
    public void CompletingChallenge_ConsumesEveryQuestionOnce()
    {
        var challenge = new QuestionChallengeEngine(CreateChallenge(), new Random(7));

        foreach (QuestionShotType shot in Enum.GetValues<QuestionShotType>())
        {
            while (challenge.GetNextQuestion(shot) is { } question)
                challenge.MarkUsed(question);
        }

        Assert.True(challenge.IsComplete);
        Assert.Equal(challenge.TotalQuestions, challenge.QuestionsUsed);
        Assert.Equal(0, challenge.QuestionsRemaining);
        Assert.All(Enum.GetValues<QuestionShotType>(),
            shot => Assert.Equal(0, challenge.AvailableFor(shot)));
    }

    [Fact]
    public void MarkUsed_RejectsQuestionThatDoesNotBelongToChallenge()
    {
        var challenge = new QuestionChallengeEngine(CreateChallenge(), new Random(7));
        MathQuestion foreignQuestion = CreateQuestion(999, QuestionShotType.Six);

        Assert.Throws<ArgumentException>(() => challenge.MarkUsed(foreignQuestion));
        Assert.Equal(0, challenge.QuestionsUsed);
    }
}
