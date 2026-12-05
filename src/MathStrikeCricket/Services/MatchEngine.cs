using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Tracks one innings and enforces the basic limited-overs scoring rules.
/// Every attempted delivery consumes one legal ball in this first game version.
/// </summary>
public sealed class MatchEngine
{
    public int Runs { get; private set; }
    public int Wickets { get; private set; }
    public int LegalBalls { get; private set; }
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

    public MatchEngine(int oversLimit)
    {
        // Keep the innings length within a sensible one-day match range.
        OversLimit = Math.Clamp(oversLimit, 1, 90);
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
    /// Awards the one-run no-ball penalty without consuming a legal delivery.
    /// The following delivery's free-hit state is managed by DeliveryRules.
    /// </summary>
    public void AddNoBall()
    {
        if (IsComplete) return;
        Runs++;
    }

    public void AddDotBall()
    {
        if (IsComplete) return;
        LegalBalls++;
    }
}
