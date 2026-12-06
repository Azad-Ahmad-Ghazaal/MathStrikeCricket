using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>One batter's score for the current innings.</summary>
public sealed class BatterScore
{
    public Player Player { get; }
    public int Runs { get; private set; }
    public int BallsFaced { get; private set; }
    public int Fours { get; private set; }
    public int Sixes { get; private set; }
    public bool IsOut { get; private set; }
    public string Dismissal { get; private set; } = "not out";

    public string StrikeRate => BallsFaced == 0 ? "0.00" : (Runs * 100.0 / BallsFaced).ToString("0.00");

    public BatterScore(Player player) => Player = player;

    /// <summary>Records one legal delivery faced and its batting outcome.</summary>
    internal void RecordBall(int runs)
    {
        if (IsOut) return;
        BallsFaced++;
        Runs += Math.Max(0, runs);
        if (runs == 4) Fours++;
        if (runs == 6) Sixes++;
    }

    /// <summary>
    /// Records a no-ball faced by the striker. It counts as a ball faced,
    /// but never as a legal ball in the bowler's over.
    /// </summary>
    internal void RecordRunsOffNoBall(int runs)
    {
        if (IsOut) return;
        BallsFaced++;
        Runs += Math.Max(0, runs);
        if (runs == 4) Fours++;
        if (runs == 6) Sixes++;
    }

    internal void Dismiss(string how = "bowled")
    {
        IsOut = true;
        Dismissal = how;
    }

    public override string ToString() =>
        $"{Player.Name,-18} {Runs,3} ({BallsFaced,2})  4s:{Fours}  6s:{Sixes}  SR:{StrikeRate}  {Dismissal}";
}

/// <summary>One bowler's figures for the current innings.</summary>
public sealed class BowlerFigures
{
    public Player Player { get; }
    public int LegalBalls { get; private set; }
    public int RunsConceded { get; private set; }
    public int Wickets { get; private set; }

    public string OversText => $"{LegalBalls / 6}.{LegalBalls % 6}";
    public string Economy => LegalBalls == 0 ? "0.00" : (RunsConceded * 6.0 / LegalBalls).ToString("0.00");

    public BowlerFigures(Player player) => Player = player;

    internal void RecordDelivery(int runs, bool wicket)
    {
        LegalBalls++;
        RunsConceded += Math.Max(0, runs);
        if (wicket) Wickets++;
    }

    /// <summary>Records runs conceded from an extra without increasing legal balls.</summary>
    internal void RecordExtra(int runs) => RunsConceded += Math.Max(0, runs);

    public override string ToString() =>
        $"{Player.Name,-18} O:{OversText}  R:{RunsConceded}  W:{Wickets}  Econ:{Economy}";
}

/// <summary>
/// Tracks the batting order, striker rotation, individual batter statistics,
/// and a simple rotating bowler list for one innings.
/// </summary>
public sealed class InningsScorecard
{
    private readonly List<Player> _battingOrder;
    private readonly List<BatterScore> _batters = [];
    private readonly List<BowlerFigures> _bowlers = [];
    private int _nextBatterIndex;
    private int _bowlerIndex;

    // A challenge may begin after part of the innings has already been played.
    private readonly int _startingRuns;
    private readonly int _startingWickets;
    private readonly int _startingLegalBalls;

    // Extras are tracked separately so the innings summary can reconcile with team totals.
    public int Byes { get; private set; }
    public int LegByes { get; private set; }
    public int NoBalls { get; private set; }
    public int Wides { get; private set; }
    public int TotalExtras => Byes + LegByes + NoBalls + Wides;

    // Team total is batter runs plus all extras; wickets and balls are derived from player figures.
    public int TotalBatRuns => _batters.Sum(batter => batter.Runs);
    public int TotalRuns => _startingRuns + TotalBatRuns + TotalExtras;
    public int WicketsLost => _startingWickets + _batters.Count(batter => batter.IsOut);
    public int LegalBallsBowled => _startingLegalBalls + _bowlers.Sum(bowler => bowler.LegalBalls);

    /// <summary>Checks that this detailed scorecard agrees with the live innings engine.</summary>
    public bool Matches(MatchEngine match) =>
        TotalRuns == match.Runs &&
        WicketsLost == match.Wickets &&
        LegalBallsBowled == match.LegalBalls &&
        TotalExtras == match.Extras;

    private readonly int _maximumBallsPerBowler;

    public IReadOnlyList<BatterScore> Batters => _batters.AsReadOnly();
    public IReadOnlyList<BowlerFigures> Bowlers => _bowlers.AsReadOnly();
    public BatterScore? Striker { get; private set; }
    public BatterScore? NonStriker { get; private set; }
    public BowlerFigures? CurrentBowler => _bowlers.Count == 0 ? null : _bowlers[_bowlerIndex % _bowlers.Count];

    public InningsScorecard(
        IReadOnlyList<Player> battingOrder,
        IReadOnlyList<Player> bowlingOrder,
        int oversLimit,
        int startingRuns = 0,
        int startingWickets = 0,
        int startingLegalBalls = 0)
    {
        if (battingOrder.Count != 11 || bowlingOrder.Count == 0)
            throw new ArgumentException("The batting XI must contain eleven players and at least one bowling option.");
        if (startingRuns < 0 || startingWickets is < 0 or > 9 ||
            startingLegalBalls < 0 || startingLegalBalls > Math.Max(1, oversLimit) * 6 ||
            battingOrder.Count - startingWickets < 2)
            throw new ArgumentOutOfRangeException(nameof(startingRuns), "The starting scorecard state is invalid.");

        _startingRuns = startingRuns;
        _startingWickets = startingWickets;
        _startingLegalBalls = startingLegalBalls;
        _battingOrder = battingOrder.ToList();
        _nextBatterIndex = startingWickets;

        // A bowler may deliver at most one fifth of the innings, rounded up.
        int inningsOvers = Math.Max(1, oversLimit);
        _maximumBallsPerBowler = Math.Max(6, ((inningsOvers + 4) / 5) * 6);

        // Ensure the available bowling group has enough capacity to complete the innings
        // without forcing any individual bowler beyond the legal over limit.
        int totalInningsBalls = inningsOvers * 6;
        int minimumBowlersRequired =
            (totalInningsBalls + _maximumBallsPerBowler - 1) / _maximumBallsPerBowler;
        if (bowlingOrder.Count < minimumBowlersRequired)
            throw new ArgumentException(
                $"At least {minimumBowlersRequired} bowlers are required for a {inningsOvers}-over innings.");

        _bowlers.AddRange(bowlingOrder.Select(player => new BowlerFigures(player)));
        // Players dismissed before a challenge are skipped; the next two form the crease.
        Striker = BringInNextBatter();
        NonStriker = BringInNextBatter();
    }

    /// <summary>Records a scoring shot, rotates strike, and changes bowler after six balls.</summary>
    public void RecordRuns(int runs)
    {
        if (Striker is null) return;
        Striker.RecordBall(runs);
        CurrentBowler?.RecordDelivery(runs, false);
        if (runs % 2 == 1) SwapStrike();
        FinishDelivery();
    }

    /// <summary>Records a wicket against the striker and brings in the next player.</summary>
    public void RecordWicket(string dismissal = "bowled")
    {
        if (Striker is null) return;
        Striker.RecordBall(0);
        Striker.Dismiss(dismissal);
        CurrentBowler?.RecordDelivery(0, true);
        // Do not introduce an eleventh batter after the tenth wicket; the innings is all out.
        if (WicketsLost >= 10)
        {
            // With ten wickets down, neither batter remains at the crease.
            Striker = null;
            NonStriker = null;
        }
        else
        {
            Striker = BringInNextBatter();
        }
        FinishDelivery();
    }

    /// <summary>
    /// Records a no-ball: the mandatory one-run penalty plus any bat runs.
    /// It counts as a ball faced for the striker, but not as a legal ball bowled.
    /// </summary>
    public void RecordNoBall(int batterRuns = 0)
    {
        if (Striker is null) return;
        int batRuns = Math.Max(0, batterRuns);
        NoBalls++;
        CurrentBowler?.RecordExtra(1 + batRuns);
        Striker.RecordRunsOffNoBall(batRuns);
        if (batRuns % 2 == 1) SwapStrike();
    }

    /// <summary>Records wide extras without charging the batter or consuming a legal ball.</summary>
    public void RecordWide(int wideRuns = 1)
    {
        // Ignore any late UI event after the innings has ended.
        if (Striker is null) return;

        int extras = Math.Max(1, wideRuns);
        Wides += extras;
        CurrentBowler?.RecordExtra(extras);
    }

    /// <summary>Records a timed-out or defensive dot ball and rotates at over end.</summary>
    public void RecordDotBall()
    {
        if (Striker is null) return;
        Striker.RecordBall(0);
        CurrentBowler?.RecordDelivery(0, false);
        FinishDelivery();
    }

    private BatterScore? BringInNextBatter()
    {
        if (_nextBatterIndex >= _battingOrder.Count) return null;
        var batter = new BatterScore(_battingOrder[_nextBatterIndex++]);
        _batters.Add(batter);
        return batter;
    }

    private void FinishDelivery()
    {
        // Every six legal deliveries complete an over and exchange ends.
        int totalBalls = LegalBallsBowled;
        if (totalBalls > 0 && totalBalls % 6 == 0)
        {
            SwapStrike();
            _bowlerIndex = FindNextAvailableBowler((_bowlerIndex + 1) % _bowlers.Count);
        }
    }

    /// <summary>Skips bowlers who have already reached their per-innings over limit.</summary>
    private int FindNextAvailableBowler(int startIndex)
    {
        for (int offset = 0; offset < _bowlers.Count; offset++)
        {
            int candidate = (startIndex + offset) % _bowlers.Count;
            if (_bowlers[candidate].LegalBalls < _maximumBallsPerBowler)
                return candidate;
        }
        return startIndex;
    }

    private void SwapStrike() => (Striker, NonStriker) = (NonStriker, Striker);

    /// <summary>Returns readable batting and bowling tables for the innings summary.</summary>
    public string BuildSummary()
    {
        var lines = new List<string>
        {
            $"INNINGS TOTAL: {TotalRuns}/{WicketsLost}  ({LegalBallsBowled / 6}.{LegalBallsBowled % 6} overs)",
            $"BATTER RUNS: {TotalBatRuns}  |  EXTRAS: {TotalExtras}",
        };
        if (_startingRuns > 0 || _startingWickets > 0 || _startingLegalBalls > 0)
        {
            lines.Add($"CHALLENGE START: {_startingRuns}/{_startingWickets} after {_startingLegalBalls / 6}.{_startingLegalBalls % 6} overs");
            lines.Add("Player figures below cover this challenge period only.");
        }
        lines.AddRange(new[] {
            "",
            "BATTING",
            "Name                 R   B   4s  6s   SR"
        });
        lines.AddRange(_batters.Select(batter =>
            $"{batter.Player.Name,-20} {batter.Runs,3} {batter.BallsFaced,3} {batter.Fours,3} {batter.Sixes,3} {batter.StrikeRate,6}  {batter.Dismissal}"));
        lines.Add($"Extras: {TotalExtras} (B {Byes}, LB {LegByes}, NB {NoBalls}, W {Wides})");
        lines.Add("");
        lines.Add("BOWLING");
        lines.Add("Name                 O      R   W   Econ");
        lines.AddRange(_bowlers.Where(bowler => bowler.LegalBalls > 0 || bowler.RunsConceded > 0 || bowler.Wickets > 0).Select(bowler =>
            $"{bowler.Player.Name,-20} {bowler.OversText,4} {bowler.RunsConceded,5} {bowler.Wickets,3} {bowler.Economy,7}"));
        if (Striker is not null || NonStriker is not null)
            lines.Add($"At crease: {Striker?.Player.Name ?? "—"}* / {NonStriker?.Player.Name ?? "—"}");
        return string.Join(Environment.NewLine, lines);
    }
}
