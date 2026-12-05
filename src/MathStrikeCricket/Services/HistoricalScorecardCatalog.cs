using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Complete batting and bowling figures for the first and third campaign levels.</summary>
public static class HistoricalScorecardCatalog
{
    private static readonly IReadOnlyList<HistoricalMatchScorecard> Scorecards =
    [
        new()
        {
            LevelNumber = 1,
            FirstInningsTeam = "India", FirstInningsRuns = 157, FirstInningsWickets = 5, FirstInningsExtras = 6, FirstInningsOvers = "20.0",
            SecondInningsTeam = "Pakistan", SecondInningsRuns = 152, SecondInningsWickets = 10, SecondInningsExtras = 12, SecondInningsOvers = "19.3",
            Result = "India won by 5 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-twenty20-world-championship-200708/match/13116.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/3687/Match",
            FirstInningsBatting =
            [
                new() { PlayerName="Gautam Gambhir", Dismissal="c Mohammad Asif b Umar Gul", Runs=75, Balls=54, Fours=8, Sixes=2 },
                new() { PlayerName="Yusuf Pathan", Dismissal="c Shoaib Malik b Mohammad Asif", Runs=15, Balls=8, Fours=1, Sixes=1 },
                new() { PlayerName="Robin Uthappa", Dismissal="c Shahid Afridi b Sohail Tanvir", Runs=8, Balls=11, Fours=1 },
                new() { PlayerName="Yuvraj Singh", Dismissal="c and b Umar Gul", Runs=14, Balls=19, Fours=1 },
                new() { PlayerName="MS Dhoni", Dismissal="b Umar Gul", Runs=6, Balls=10 },
                new() { PlayerName="Rohit Sharma", Dismissal="not out", Runs=30, Balls=16, Fours=2, Sixes=1, NotOut=true },
                new() { PlayerName="Irfan Pathan", Dismissal="not out", Runs=3, Balls=3, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Mohammad Asif", OversInBalls=18, RunsConceded=25, Wickets=1 },
                new() { PlayerName="Sohail Tanvir", OversInBalls=24, RunsConceded=29, Wickets=1, Wides=2 },
                new() { PlayerName="Shahid Afridi", OversInBalls=24, RunsConceded=30 },
                new() { PlayerName="Mohammad Hafeez", OversInBalls=18, RunsConceded=25 },
                new() { PlayerName="Umar Gul", OversInBalls=24, RunsConceded=28, Wickets=3, Wides=1, NoBalls=1 },
                new() { PlayerName="Yasir Arafat", OversInBalls=12, RunsConceded=19 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Mohammad Hafeez", Dismissal="c Uthappa b RP Singh", Runs=1, Balls=3 },
                new() { PlayerName="Imran Nazir", Dismissal="run out Uthappa", Runs=33, Balls=14, Fours=4, Sixes=2 },
                new() { PlayerName="Kamran Akmal", Dismissal="b RP Singh", Runs=0, Balls=3 },
                new() { PlayerName="Younis Khan", Dismissal="c Yusuf Pathan b Joginder Sharma", Runs=24, Balls=24, Fours=4 },
                new() { PlayerName="Shoaib Malik", Dismissal="c Rohit Sharma b Irfan Pathan", Runs=8, Balls=17 },
                new() { PlayerName="Misbah-ul-Haq", Dismissal="c S Sreesanth b Joginder Sharma", Runs=43, Balls=38, Sixes=4 },
                new() { PlayerName="Shahid Afridi", Dismissal="c S Sreesanth b Irfan Pathan", Runs=0, Balls=1 },
                new() { PlayerName="Yasir Arafat", Dismissal="b Irfan Pathan", Runs=15, Balls=11, Fours=2 },
                new() { PlayerName="Sohail Tanvir", Dismissal="b S Sreesanth", Runs=12, Balls=4, Sixes=2 },
                new() { PlayerName="Umar Gul", Dismissal="b RP Singh", Runs=0, Balls=2 },
                new() { PlayerName="Mohammad Asif", Dismissal="not out", Runs=4, Balls=1, Fours=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="RP Singh", OversInBalls=24, RunsConceded=26, Wickets=3, NoBalls=1 },
                new() { PlayerName="S Sreesanth", OversInBalls=24, Maidens=1, RunsConceded=44, Wickets=1, Wides=2 },
                new() { PlayerName="Joginder Sharma", OversInBalls=21, RunsConceded=20, Wickets=2, Wides=2 },
                new() { PlayerName="Yusuf Pathan", OversInBalls=6, RunsConceded=5 },
                new() { PlayerName="Irfan Pathan", OversInBalls=24, RunsConceded=16, Wickets=3, Wides=1 },
                new() { PlayerName="Harbhajan Singh", OversInBalls=18, RunsConceded=36, Wides=1 }
            ]
        },
        new()
        {
            LevelNumber = 3,
            FirstInningsTeam = "Pakistan", FirstInningsRuns = 338, FirstInningsWickets = 4, FirstInningsExtras = 25, FirstInningsOvers = "50.0",
            SecondInningsTeam = "India", SecondInningsRuns = 158, SecondInningsWickets = 10, SecondInningsExtras = 3, SecondInningsOvers = "30.3",
            Result = "Pakistan won by 180 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-champions-trophy-2017/match/30189.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/16714/pak-vs-ind-final-icc-champions-trophy-2017",
            FirstInningsBatting =
            [
                new() { PlayerName="Azhar Ali", Dismissal="run out (Bumrah/Dhoni)", Runs=59, Balls=71, Fours=6, Sixes=1 },
                new() { PlayerName="Fakhar Zaman", Dismissal="c Jadeja b Hardik Pandya", Runs=114, Balls=106, Fours=12, Sixes=3 },
                new() { PlayerName="Babar Azam", Dismissal="c Yuvraj b Kedar Jadhav", Runs=46, Balls=52, Fours=4 },
                new() { PlayerName="Shoaib Malik", Dismissal="c Kedar Jadhav b Bhuvneshwar", Runs=12, Balls=16, Sixes=1 },
                new() { PlayerName="Mohammad Hafeez", Dismissal="not out", Runs=57, Balls=37, Fours=4, Sixes=3, NotOut=true },
                new() { PlayerName="Imad Wasim", Dismissal="not out", Runs=25, Balls=21, Fours=1, Sixes=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Bhuvneshwar Kumar", OversInBalls=60, Maidens=2, RunsConceded=44, Wickets=1, Wides=1 },
                new() { PlayerName="Jasprit Bumrah", OversInBalls=54, RunsConceded=68, Wides=5, NoBalls=3 },
                new() { PlayerName="Ravichandran Ashwin", OversInBalls=60, RunsConceded=70, Wides=4 },
                new() { PlayerName="Hardik Pandya", OversInBalls=60, RunsConceded=53, Wickets=1, Wides=1 },
                new() { PlayerName="Ravindra Jadeja", OversInBalls=48, RunsConceded=67 },
                new() { PlayerName="Kedar Jadhav", OversInBalls=18, RunsConceded=27, Wickets=1, Wides=2 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Rohit Sharma", Dismissal="lbw b Mohammad Amir", Runs=0, Balls=3 },
                new() { PlayerName="Shikhar Dhawan", Dismissal="c Sarfaraz b Mohammad Amir", Runs=21, Balls=22, Fours=4 },
                new() { PlayerName="Virat Kohli", Dismissal="c Shadab b Mohammad Amir", Runs=5, Balls=9 },
                new() { PlayerName="Yuvraj Singh", Dismissal="lbw b Shadab Khan", Runs=22, Balls=31, Fours=4 },
                new() { PlayerName="MS Dhoni", Dismissal="c Imad Wasim b Hasan Ali", Runs=4, Balls=16 },
                new() { PlayerName="Kedar Jadhav", Dismissal="c Sarfaraz b Shadab Khan", Runs=9, Balls=13, Fours=2 },
                new() { PlayerName="Hardik Pandya", Dismissal="run out (Hafeez/Hasan Ali)", Runs=76, Balls=43, Fours=4, Sixes=6 },
                new() { PlayerName="Ravindra Jadeja", Dismissal="c Babar Azam b Junaid Khan", Runs=15, Balls=26 },
                new() { PlayerName="Ravichandran Ashwin", Dismissal="c Sarfaraz b Hasan Ali", Runs=1, Balls=3 },
                new() { PlayerName="Bhuvneshwar Kumar", Dismissal="not out", Runs=1, Balls=8, NotOut=true },
                new() { PlayerName="Jasprit Bumrah", Dismissal="c Sarfaraz b Hasan Ali", Runs=1, Balls=9 }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Mohammad Amir", OversInBalls=36, Maidens=2, RunsConceded=16, Wickets=3 },
                new() { PlayerName="Junaid Khan", OversInBalls=36, Maidens=1, RunsConceded=20, Wickets=1, Wides=1 },
                new() { PlayerName="Mohammad Hafeez", OversInBalls=6, RunsConceded=13 },
                new() { PlayerName="Hasan Ali", OversInBalls=39, Maidens=1, RunsConceded=19, Wickets=3 },
                new() { PlayerName="Shadab Khan", OversInBalls=42, RunsConceded=60, Wickets=2 },
                new() { PlayerName="Imad Wasim", OversInBalls=3, RunsConceded=3 },
                new() { PlayerName="Fakhar Zaman", OversInBalls=21, RunsConceded=25 }
            ]
        }
    ];

    public static IReadOnlyList<HistoricalMatchScorecard> GetVerifiedScorecards()
    {
        foreach (HistoricalMatchScorecard scorecard in Scorecards)
            scorecard.Validate();
        return Scorecards;
    }

    public static HistoricalMatchScorecard? GetByLevel(int levelNumber) =>
        GetVerifiedScorecards().SingleOrDefault(scorecard => scorecard.LevelNumber == levelNumber);
}
