using MathStrikeCricket.Services;
using Xunit;

namespace MathStrikeCricket.Tests;

/// <summary>Checks that campaign progression unlocks levels in complete batches of five.</summary>
public sealed class LevelProgressStoreTests
{
    private static readonly int[] CampaignLevels = [1, 2, 3, 4, 5, 6, 7, 8, 9, 11];

    [Fact]
    public void NoCompletedLevels_OnlyFirstFiveAreUnlocked()
    {
        Assert.Equal(5, LevelProgressStore.GetUnlockedCount(CampaignLevels, new HashSet<int>()));
    }

    [Fact]
    public void FourCompletedLevels_DoNotUnlockNextBatch()
    {
        var completed = new HashSet<int> { 1, 2, 3, 4 };
        Assert.Equal(5, LevelProgressStore.GetUnlockedCount(CampaignLevels, completed));
    }

    [Fact]
    public void CompletingFirstFive_UnlocksNextFive()
    {
        var completed = new HashSet<int> { 1, 2, 3, 4, 5 };
        Assert.Equal(10, LevelProgressStore.GetUnlockedCount(CampaignLevels, completed));
    }

    [Fact]
    public void IncompletePreviousBatch_BlocksFurtherUnlocksEvenIfLaterIdsAreMarked()
    {
        var completed = new HashSet<int> { 1, 2, 3, 4, 6, 7, 8, 9, 11 };
        Assert.Equal(5, LevelProgressStore.GetUnlockedCount(CampaignLevels, completed));
    }

    [Fact]
    public void EmptyCampaign_HasNoUnlockedLevels()
    {
        Assert.Equal(0, LevelProgressStore.GetUnlockedCount(Array.Empty<int>(), new HashSet<int>()));
    }
    [Fact]
    public void EveryCampaignFixture_HasBothTeamsInTheLocalTeamCatalogue()
    {
        var availableTeams = TeamCatalog.GetTeams()
            .Select(team => team.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.All(MatchLevelCatalog.GetLevels(), level =>
        {
            Assert.Contains(level.TeamA, availableTeams);
            Assert.Contains(level.TeamB, availableTeams);
        });
    }

}
