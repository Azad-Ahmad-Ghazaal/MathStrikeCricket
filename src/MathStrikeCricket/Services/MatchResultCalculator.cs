namespace MathStrikeCricket.Services;

/// <summary>Describes the final outcome of a completed two-innings match.</summary>
public sealed record MatchResult(string Summary, string WinnerLine);

/// <summary>
/// Calculates the match result independently of the WinForms presentation,
/// making wins, run margins, and ties straightforward to regression-test.
/// </summary>
public static class MatchResultCalculator
{
    public static MatchResult Calculate(
        string firstInningsTeam,
        string chasingTeam,
        int firstInningsRuns,
        int chaseRuns,
        int chaseWickets,
        int target)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstInningsTeam);
        ArgumentException.ThrowIfNullOrWhiteSpace(chasingTeam);

        if (chaseRuns >= target)
        {
            int wicketsRemaining = Math.Clamp(10 - chaseWickets, 0, 10);
            return new MatchResult(
                $"{chasingTeam} won by {wicketsRemaining} wicket(s)!",
                chasingTeam);
        }

        if (chaseRuns == firstInningsRuns)
            return new MatchResult("The match is tied!", "TIE");

        int runMargin = Math.Max(0, firstInningsRuns - chaseRuns);
        return new MatchResult(
            $"{firstInningsTeam} won by {runMargin} run(s)!",
            firstInningsTeam);
    }
}
