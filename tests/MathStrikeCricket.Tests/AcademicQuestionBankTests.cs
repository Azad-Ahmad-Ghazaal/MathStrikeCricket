using Xunit;
using MathStrikeCricket.Models;
using MathStrikeCricket.Services;

namespace MathStrikeCricket.Tests;

public sealed class AcademicQuestionBankTests
{
    [Fact]
    public void Bank_ContainsExactlyTwoHundredValidQuestions()
    {
        var bank = new AcademicQuestionBank(new Random(42));
        var questions = Enumerable.Range(0, bank.TotalQuestions)
            .Select(_ => bank.GetNextQuestion(DifficultyLevel.Hard)!)
            .ToList();

        Assert.Equal(200, questions.Count);
        Assert.Equal(200, questions.Select(question => question.Id).Distinct().Count());
        Assert.All(questions, question => question.Validate());
        Assert.All(questions, question => Assert.Equal(4, question.Options.Count));
    }

    [Fact]
    public void Bank_ContainsMathsPhysicsNumericalAndConceptualCategories()
    {
        var bank = new AcademicQuestionBank(new Random(7));
        var questions = Enumerable.Range(0, 200)
            .Select(_ => bank.GetNextQuestion(DifficultyLevel.Hard)!)
            .ToList();

        Assert.Equal(50, questions.Count(q => q.Subject == MathSubject.Mathematics));
        Assert.Equal(50, questions.Count(q => q.Subject == MathSubject.Physics));
        Assert.Equal(50, questions.Count(q => q.Subject == MathSubject.Algebra ||
            q.Subject == MathSubject.Mathematics11 || q.Subject == MathSubject.Mathematics12 ||
            q.Subject == MathSubject.Trigonometry));
        Assert.Equal(50, questions.Count(q => q.Subject == MathSubject.PhysicsNumericals));
    }

    [Fact]
    public void Bank_ContainsEqualSingleDoubleFourAndSixScoringQuestions()
    {
        var bank = new AcademicQuestionBank(new Random(21));
        var questions = Enumerable.Range(0, 200)
            .Select(_ => bank.GetNextQuestion(DifficultyLevel.Hard)!)
            .ToList();

        Assert.Equal(50, questions.Count(q => q.ShotType == QuestionShotType.Single));
        Assert.Equal(50, questions.Count(q => q.ShotType == QuestionShotType.Double));
        Assert.Equal(50, questions.Count(q => q.ShotType == QuestionShotType.Four));
        Assert.Equal(50, questions.Count(q => q.ShotType == QuestionShotType.Six));
    }

    [Fact]
    public void Bank_ShufflesAgainOnlyAfterAllQuestionsHaveBeenUsed()
    {
        var bank = new AcademicQuestionBank(new Random(12));
        var firstCycle = Enumerable.Range(0, 200)
            .Select(_ => bank.GetNextQuestion(DifficultyLevel.Hard)!.Id)
            .ToHashSet();

        Assert.Equal(200, firstCycle.Count);
        Assert.Equal(0, bank.RemainingQuestions);

        MathQuestion? next = bank.GetNextQuestion(DifficultyLevel.Hard);

        Assert.NotNull(next);
        Assert.Equal(199, bank.RemainingQuestions);
    }
}
