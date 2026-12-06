using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Tracks one innings and enforces limited-overs scoring rules.
/// Legal deliveries consume a ball; wides and no-balls add extras without doing so.
/// </summary>
public sealed class MatchEngine
{
    public int Runs { get; private set; }
    public int Wickets { get; private set; }
    public int LegalBalls { get; private set; }
    public int NoBalls { get; private set; }
    public int Wides { get; private set; }
    public int Extras => NoBalls + Wides;
    public int OversLimit { get; }
    public int Target { get; set; }

    /// <summary>True when the batting side is all out, overs are complete, or the chase is won.</summary>
    public bool IsComplete =>
        Wickets >= 10 ||
        LegalBalls >= OversLimit * 6 ||
        (Target > 0 && Runs >= Target);

    public int BallsRemaining => Math.Max(0, OversLimit * 6 - LegalBalls);
    public int RunsRequired => Target <= 0 ? 0 : Math.Max(0, Target - Runs);

    public string OversText => $"{LegalBalls / 6}.{LegalBalls % 6}";

    public string RunRate =>
        LegalBalls == 0 ? "0.00" : (Runs * 6.0 / LegalBalls).ToString("0.00");

    public string RequiredRunRate =>
        BallsRemaining == 0 || RunsRequired == 0
            ? "0.00"
            : (RunsRequired * 6.0 / BallsRemaining).ToString("0.00");

    public MatchEngine(
        int oversLimit,
        int initialRuns = 0,
        int initialWickets = 0,
        int initialLegalBalls = 0)
    {
        // Keep the innings length within a sensible one-day match range.
        OversLimit = Math.Clamp(oversLimit, 1, 90);

        // Challenge levels can begin part-way through an innings.
        if (initialRuns < 0 || initialWickets is < 0 or > 10 ||
            initialLegalBalls < 0 || initialLegalBalls > OversLimit * 6)
            throw new ArgumentOutOfRangeException(nameof(initialRuns), "The starting innings state is invalid.");

        Runs = initialRuns;
        Wickets = initialWickets;
        LegalBalls = initialLegalBalls;
    }

    public void AddRuns(int runs)
    {
        if (IsComplete) return;

        // Negative scores are not valid cricket deliveries.
        Runs += Math.Max(0, runs);
        LegalBalls++;
    }

    public void AddWicket()
    {
        if (IsComplete) return;

        Wickets = Math.Min(10, Wickets + 1);
        LegalBalls++;
    }

    /// <summary>
    /// Awards the mandatory no-ball extra plus any runs scored from the bat.
    /// A no-ball is an extra delivery and never consumes a legal ball.
    /// </summary>
    public void AddNoBall(int batterRuns = 0)
    {
        if (IsComplete) return;
        int batRuns = Math.Max(0, batterRuns);
        NoBalls++;
        Runs += 1 + batRuns;
    }

    /// <summary>
    /// Adds wide extras without consuming a legal delivery.
    /// The supplied value is the total wide penalty for this delivery.
    /// </summary>
    public void AddWide(int wideRuns = 1)
    {
        if (IsComplete) return;
        int extras = Math.Max(1, wideRuns);
        Wides += extras;
        Runs += extras;
    }

    public void AddDotBall()
    {
        if (IsComplete) return;
        LegalBalls++;
    }

    /// <summary>
    /// Advances an innings to a later simulated checkpoint without replaying each skipped ball.
    /// This is reserved for the campaign's planned fast-forward sections.
    /// </summary>
    public void FastForwardTo(int runs, int wickets, int legalBalls)
    {
        if (IsComplete)
            return;

        if (runs < Runs || wickets < Wickets || wickets is < 0 or > 10 ||
            legalBalls < LegalBalls || legalBalls > OversLimit * 6)
            throw new ArgumentOutOfRangeException(nameof(runs),
                "A fast-forward checkpoint cannot move an innings backwards or exceed its limits.");

        Runs = runs;
        Wickets = wickets;
        LegalBalls = legalBalls;
    }
}
