using Xunit;
using MathStrikeCricket.Services;

namespace MathStrikeCricket.Tests;

public sealed class ChallengeSituationCatalogTests
{
    [Fact]
    public void GetAll_ReturnsTenCampaignSituations()
    {
        var situations = ChallengeSituationCatalog.GetAll();

        Assert.Equal(10, situations.Count);
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11 },
            situations.Select(item => item.LevelNumber));
    }

    [Fact]
    public void CampaignSituations_UseDifferentWicketPressures()
    {
        var wickets = ChallengeSituationCatalog.GetAll().Select(item => item.WicketsLost).ToArray();
        Assert.Contains(0, wickets);
        Assert.Contains(4, wickets);
        Assert.Contains(7, wickets);
        Assert.Contains(8, wickets);
        Assert.Contains(9, wickets);
        Assert.True(wickets.Distinct().Count() >= 7);
    }

    [Fact]
    public void EverySituation_CalculatesChaseRequirements()
    {
        foreach (var situation in ChallengeSituationCatalog.GetAll())
        {
            Assert.Equal(situation.Target - situation.CurrentRuns, situation.RunsRequired);
            Assert.Equal(10 - situation.WicketsLost, situation.WicketsRemaining);
            Assert.Equal(situation.InningsOvers * 6 - situation.BallsBowled, situation.BallsRemaining);
            Assert.True(situation.RequiredRunRate >= 0);
        }
    }

    [Fact]
    public void CampaignHasFiveBattingAndFiveBowlingChallenges()
    {
        var situations = ChallengeSituationCatalog.GetAll();
        Assert.Equal(5, situations.Count(item => item.Perspective == MathStrikeCricket.Models.ChallengePerspective.Batting));
        Assert.Equal(5, situations.Count(item => item.Perspective == MathStrikeCricket.Models.ChallengePerspective.Bowling));
    }

    [Fact]
    public void BowlingChallengesRemainWithinAchievablePressureRanges()
    {
        foreach (var situation in ChallengeSituationCatalog.GetAll()
                     .Where(item => item.Perspective == MathStrikeCricket.Models.ChallengePerspective.Bowling))
        {
            Assert.InRange(situation.RunsRequired, 15, 90);
            Assert.True(situation.BallsRemaining >= 12);
        }
    }

    [Fact]
    public void LevelElevenIsAOneWicketTwoOverBowlingDefence()
    {
        var situation = ChallengeSituationCatalog.GetForLevel(11);
        Assert.Equal(MathStrikeCricket.Models.ChallengePerspective.Bowling, situation.Perspective);
        Assert.Equal(135, situation.CurrentRuns);
        Assert.Equal(9, situation.WicketsLost);
        Assert.Equal(1, situation.WicketsRemaining);
        Assert.Equal(155, situation.Target);
        Assert.Equal(20, situation.RunsRequired);
        Assert.Equal(12, situation.BallsRemaining);
        Assert.Equal(18, situation.CompletedOvers);
    }

    [Fact]
    public void UnknownLevel_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => ChallengeSituationCatalog.GetForLevel(10));
    }
}
