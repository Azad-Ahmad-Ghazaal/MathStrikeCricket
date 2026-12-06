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
    public void CampaignSituations_CoverZeroThroughNineWickets()
    {
        var wickets = ChallengeSituationCatalog.GetAll()
            .Select(item => item.WicketsLost)
            .OrderBy(value => value)
            .ToArray();

        Assert.Equal(Enumerable.Range(0, 10), wickets);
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
    public void LevelEleven_StartsWithNineWicketsAndOneOverRemaining()
    {
        var situation = ChallengeSituationCatalog.GetForLevel(11);

        Assert.Equal(159, situation.CurrentRuns);
        Assert.Equal(9, situation.WicketsLost);
        Assert.Equal(1, situation.WicketsRemaining);
        Assert.Equal(260, situation.Target);
        Assert.Equal(101, situation.RunsRequired);
        Assert.Equal(6, situation.BallsRemaining);
        Assert.Equal(19, situation.CompletedOvers);
    }

    [Fact]
    public void UnknownLevel_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => ChallengeSituationCatalog.GetForLevel(10));
    }
}
