using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Tracks the current innings and applies cricket scoring rules.
/// </summary>
public sealed class MatchEngine
{
    public int Runs { get; private set; }
    public int Wickets { get; private set; }
    public int LegalBalls { get; private set; }
    public int OversLimit { get; }
    public int Target { get; set; }
    public bool IsComplete => Wickets >= 10 || LegalBalls >= OversLimit * 6 ||
                              (Target > 0 && Runs >= Target);

    public MatchEngine(int oversLimit)
    {
        OversLimit = Math.Clamp(oversLimit, 1, 90);
    }

    public void AddRuns(int runs)
    {
        if (IsComplete) return;
        Runs += Math.Max(0, runs);
        LegalBalls++;
    }

    public void AddWicket()
    {
        if (IsComplete) return;
        Wickets++;
        LegalBalls++;
    }

    public void AddDotBall()
    {
        if (IsComplete) return;
        LegalBalls++;
    }

    public string OversText => $"{LegalBalls / 6}.{LegalBalls % 6}";
    public string RunRate => LegalBalls == 0 ? "0.00" : (Runs * 6.0 / LegalBalls).ToString("0.00");
}
