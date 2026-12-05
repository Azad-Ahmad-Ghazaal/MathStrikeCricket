using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>Complete batting and bowling figures for verified historical campaign levels.</summary>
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
            LevelNumber = 2,
            FirstInningsTeam = "Pakistan", FirstInningsRuns = 146, FirstInningsWickets = 10, FirstInningsExtras = 7, FirstInningsOvers = "19.1",
            SecondInningsTeam = "India", SecondInningsRuns = 150, SecondInningsWickets = 5, SecondInningsExtras = 2, SecondInningsOvers = "19.4",
            Result = "India won by 5 wickets",
            OfficialScorecardUrl = "https://www.pcb.com.pk/acc-mens-t20-asia-cup-2025/match/36280.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/130179/asia-cup-2025-final",
            FirstInningsBatting =
            [
                new() { PlayerName="Sahibzada Farhan", Dismissal="c Tilak Varma b Varun Chakaravarthy", Runs=57, Balls=38, Fours=5, Sixes=3 },
                new() { PlayerName="Fakhar Zaman", Dismissal="c Kuldeep Yadav b Varun Chakaravarthy", Runs=46, Balls=35, Fours=2, Sixes=2 },
                new() { PlayerName="Saim Ayub", Dismissal="c Jasprit Bumrah b Kuldeep Yadav", Runs=14, Balls=11, Fours=2 },
                new() { PlayerName="Mohammad Haris", Dismissal="c Rinku Singh b Axar Patel", Runs=0, Balls=2 },
                new() { PlayerName="Salman Ali Agha", Dismissal="c Sanju Samson b Kuldeep Yadav", Runs=8, Balls=7 },
                new() { PlayerName="Hussain Talat", Dismissal="c Sanju Samson b Axar Patel", Runs=1, Balls=2 },
                new() { PlayerName="Mohammad Nawaz", Dismissal="c Rinku Singh b Jasprit Bumrah", Runs=6, Balls=9 },
                new() { PlayerName="Shaheen Afridi", Dismissal="lbw b Kuldeep Yadav", Runs=0, Balls=3 },
                new() { PlayerName="Faheem Ashraf", Dismissal="c Tilak Varma b Kuldeep Yadav", Runs=0, Balls=2 },
                new() { PlayerName="Haris Rauf", Dismissal="b Jasprit Bumrah", Runs=6, Balls=4, Fours=1 },
                new() { PlayerName="Abrar Ahmed", Dismissal="not out", Runs=1, Balls=2, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Shivam Dube", OversInBalls=18, RunsConceded=23 },
                new() { PlayerName="Jasprit Bumrah", OversInBalls=19, RunsConceded=25, Wickets=2 },
                new() { PlayerName="Varun Chakaravarthy", OversInBalls=24, RunsConceded=30, Wickets=2 },
                new() { PlayerName="Axar Patel", OversInBalls=24, RunsConceded=26, Wickets=2 },
                new() { PlayerName="Kuldeep Yadav", OversInBalls=24, RunsConceded=30, Wickets=4, Wides=4 },
                new() { PlayerName="Tilak Varma", OversInBalls=6, RunsConceded=9 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Abhishek Sharma", Dismissal="c Haris Rauf b Faheem Ashraf", Runs=5, Balls=6, Fours=1 },
                new() { PlayerName="Shubman Gill", Dismissal="c Haris Rauf b Faheem Ashraf", Runs=12, Balls=10, Fours=1 },
                new() { PlayerName="Suryakumar Yadav", Dismissal="c Salman Ali Agha b Shaheen Afridi", Runs=1, Balls=5 },
                new() { PlayerName="Tilak Varma", Dismissal="not out", Runs=69, Balls=53, Fours=3, Sixes=4, NotOut=true },
                new() { PlayerName="Sanju Samson", Dismissal="c Sahibzada Farhan b Abrar Ahmed", Runs=24, Balls=21, Fours=2, Sixes=1 },
                new() { PlayerName="Shivam Dube", Dismissal="c Shaheen Afridi b Faheem Ashraf", Runs=33, Balls=22, Fours=2, Sixes=2 },
                new() { PlayerName="Rinku Singh", Dismissal="not out", Runs=4, Balls=1, Fours=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Shaheen Afridi", OversInBalls=24, RunsConceded=20, Wickets=1 },
                new() { PlayerName="Faheem Ashraf", OversInBalls=24, RunsConceded=29, Wickets=3 },
                new() { PlayerName="Mohammad Nawaz", OversInBalls=6, RunsConceded=6 },
                new() { PlayerName="Haris Rauf", OversInBalls=22, RunsConceded=50, Wides=1 },
                new() { PlayerName="Abrar Ahmed", OversInBalls=24, RunsConceded=29, Wickets=1, Wides=1 },
                new() { PlayerName="Saim Ayub", OversInBalls=18, RunsConceded=16 }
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
        },
        new()
        {
            LevelNumber = 4,
            FirstInningsTeam = "Pakistan", FirstInningsRuns = 249, FirstInningsWickets = 6, FirstInningsExtras = 32, FirstInningsOvers = "50.0",
            SecondInningsTeam = "England", SecondInningsRuns = 227, SecondInningsWickets = 10, SecondInningsExtras = 24, SecondInningsOvers = "49.2",
            Result = "Pakistan won by 22 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/benson-and-hedges-world-cup-199192/match/4684.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/6802/eng-vs-pak-final-benson-hedges-world-cup-1992",
            FirstInningsBatting =
            [
                new() { PlayerName="Aamer Sohail", Dismissal="c Alec Stewart b Derek Pringle", Runs=4, Balls=19 },
                new() { PlayerName="Ramiz Raja", Dismissal="lbw b Derek Pringle", Runs=8, Balls=26, Fours=1 },
                new() { PlayerName="Imran Khan", Dismissal="c Richard Illingworth b Ian Botham", Runs=72, Balls=110, Fours=5, Sixes=1 },
                new() { PlayerName="Javed Miandad", Dismissal="c Ian Botham b Richard Illingworth", Runs=58, Balls=98, Fours=4 },
                new() { PlayerName="Inzamam-ul-Haq", Dismissal="b Derek Pringle", Runs=42, Balls=35, Fours=4 },
                new() { PlayerName="Wasim Akram", Dismissal="run out", Runs=33, Balls=19, Fours=4 },
                new() { PlayerName="Saleem Malik", Dismissal="not out", Runs=0, Balls=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Derek Pringle", OversInBalls=60, Maidens=2, RunsConceded=22, Wickets=3, Wides=3, NoBalls=5 },
                new() { PlayerName="Chris Lewis", OversInBalls=60, Maidens=2, RunsConceded=52, Wides=1, NoBalls=2 },
                new() { PlayerName="Ian Botham", OversInBalls=42, RunsConceded=42, Wickets=1 },
                new() { PlayerName="Phil DeFreitas", OversInBalls=60, Maidens=1, RunsConceded=42, Wides=1 },
                new() { PlayerName="Richard Illingworth", OversInBalls=60, RunsConceded=50, Wickets=1 },
                new() { PlayerName="Dermot Reeve", OversInBalls=18, RunsConceded=22, Wides=1 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Graham Gooch", Dismissal="c Aaqib Javed b Mushtaq Ahmed", Runs=29, Balls=66, Fours=1 },
                new() { PlayerName="Ian Botham", Dismissal="c Moin Khan b Wasim Akram", Runs=0, Balls=6 },
                new() { PlayerName="Alec Stewart", Dismissal="c Moin Khan b Aaqib Javed", Runs=7, Balls=16, Fours=1 },
                new() { PlayerName="Graeme Hick", Dismissal="lbw b Mushtaq Ahmed", Runs=17, Balls=36, Fours=1 },
                new() { PlayerName="Neil Fairbrother", Dismissal="c Moin Khan b Aaqib Javed", Runs=62, Balls=70, Fours=3 },
                new() { PlayerName="Allan Lamb", Dismissal="b Wasim Akram", Runs=31, Balls=41, Fours=2 },
                new() { PlayerName="Chris Lewis", Dismissal="b Wasim Akram", Runs=0, Balls=1 },
                new() { PlayerName="Dermot Reeve", Dismissal="c Ramiz Raja b Mushtaq Ahmed", Runs=15, Balls=32 },
                new() { PlayerName="Derek Pringle", Dismissal="not out", Runs=18, Balls=16, Fours=1, NotOut=true },
                new() { PlayerName="Phil DeFreitas", Dismissal="run out", Runs=10, Balls=8 },
                new() { PlayerName="Richard Illingworth", Dismissal="c Ramiz Raja b Imran Khan", Runs=14, Balls=10, Fours=2 }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Wasim Akram", OversInBalls=60, RunsConceded=49, Wickets=3, Wides=6, NoBalls=4 },
                new() { PlayerName="Aaqib Javed", OversInBalls=60, Maidens=2, RunsConceded=27, Wickets=2, Wides=3, NoBalls=1 },
                new() { PlayerName="Mushtaq Ahmed", OversInBalls=60, Maidens=1, RunsConceded=41, Wickets=3, Wides=1 },
                new() { PlayerName="Ijaz Ahmed", OversInBalls=18, RunsConceded=13, Wides=2 },
                new() { PlayerName="Imran Khan", OversInBalls=38, RunsConceded=43, Wickets=1, NoBalls=1 },
                new() { PlayerName="Aamer Sohail", OversInBalls=60, RunsConceded=49, Wides=1 }
            ]
        },
        new()
        {
            LevelNumber = 5,
            FirstInningsTeam = "Sri Lanka", FirstInningsRuns = 274, FirstInningsWickets = 6, FirstInningsExtras = 12, FirstInningsOvers = "50.0",
            SecondInningsTeam = "India", SecondInningsRuns = 277, SecondInningsWickets = 4, SecondInningsExtras = 15, SecondInningsOvers = "48.2",
            Result = "India won by 6 wickets",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-world-cup-201011/match/27970.html",
            CrossCheckUrl = "https://mlb.cricbuzz.com/live-cricket-scorecard/2215/ind-vs-sl-final-icc-world-cup-2011",
            FirstInningsBatting =
            [
                new() { PlayerName="Upul Tharanga", Dismissal="c Virender Sehwag b Zaheer Khan", Runs=2, Balls=20 },
                new() { PlayerName="Tillakaratne Dilshan", Dismissal="b Harbhajan Singh", Runs=33, Balls=49, Fours=3 },
                new() { PlayerName="Kumar Sangakkara", Dismissal="c MS Dhoni b Yuvraj Singh", Runs=48, Balls=67, Fours=5 },
                new() { PlayerName="Mahela Jayawardene", Dismissal="not out", Runs=103, Balls=88, Fours=13, NotOut=true },
                new() { PlayerName="Thilan Samaraweera", Dismissal="lbw b Yuvraj Singh", Runs=21, Balls=34, Fours=2 },
                new() { PlayerName="Chamara Kapugedera", Dismissal="c Suresh Raina b Zaheer Khan", Runs=1, Balls=5 },
                new() { PlayerName="Nuwan Kulasekara", Dismissal="run out (MS Dhoni)", Runs=32, Balls=30, Fours=1, Sixes=1 },
                new() { PlayerName="Thisara Perera", Dismissal="not out", Runs=22, Balls=9, Fours=3, Sixes=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Zaheer Khan", OversInBalls=60, Maidens=3, RunsConceded=60, Wickets=2, Wides=1 },
                new() { PlayerName="S Sreesanth", OversInBalls=48, RunsConceded=52, NoBalls=2 },
                new() { PlayerName="Munaf Patel", OversInBalls=54, RunsConceded=41, Wides=1 },
                new() { PlayerName="Harbhajan Singh", OversInBalls=60, RunsConceded=50, Wickets=1, Wides=1 },
                new() { PlayerName="Yuvraj Singh", OversInBalls=60, RunsConceded=49, Wickets=2 },
                new() { PlayerName="Sachin Tendulkar", OversInBalls=12, RunsConceded=12, Wides=3 },
                new() { PlayerName="Virat Kohli", OversInBalls=6, RunsConceded=6 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Virender Sehwag", Dismissal="lbw b Lasith Malinga", Runs=0, Balls=2 },
                new() { PlayerName="Sachin Tendulkar", Dismissal="c Kumar Sangakkara b Lasith Malinga", Runs=18, Balls=14, Fours=2 },
                new() { PlayerName="Gautam Gambhir", Dismissal="b Thisara Perera", Runs=97, Balls=122, Fours=9 },
                new() { PlayerName="Virat Kohli", Dismissal="c and b Tillakaratne Dilshan", Runs=35, Balls=49, Fours=4 },
                new() { PlayerName="MS Dhoni", Dismissal="not out", Runs=91, Balls=79, Fours=8, Sixes=2, NotOut=true },
                new() { PlayerName="Yuvraj Singh", Dismissal="not out", Runs=21, Balls=24, Fours=2, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Lasith Malinga", OversInBalls=54, RunsConceded=42, Wickets=2, Wides=2 },
                new() { PlayerName="Nuwan Kulasekara", OversInBalls=50, RunsConceded=64 },
                new() { PlayerName="Thisara Perera", OversInBalls=54, RunsConceded=55, Wickets=1, Wides=2 },
                new() { PlayerName="Suraj Randiv", OversInBalls=54, RunsConceded=43 },
                new() { PlayerName="Tillakaratne Dilshan", OversInBalls=30, RunsConceded=27, Wickets=1, Wides=1 },
                new() { PlayerName="Muttiah Muralitharan", OversInBalls=48, RunsConceded=39, Wides=1 }
            ]
        },
        new()
        {
            LevelNumber = 6,
            FirstInningsTeam = "India", FirstInningsRuns = 176, FirstInningsWickets = 7, FirstInningsExtras = 7, FirstInningsOvers = "20.0",
            SecondInningsTeam = "South Africa", SecondInningsRuns = 169, SecondInningsWickets = 8, SecondInningsExtras = 9, SecondInningsOvers = "20.0",
            Result = "India won by 7 runs",
            OfficialScorecardUrl = "https://www.bcci.tv/matches/0aaa903c-1b4e-4647-b739-bdfa695798f4/south-africa-vs-india/scorecard",
            CrossCheckUrl = "https://mlb.cricbuzz.com/live-cricket-scorecard/87878/icc-mens-t20-world-cup-2024-final",
            FirstInningsBatting =
            [
                new() { PlayerName="Rohit Sharma", Dismissal="c Heinrich Klaasen b Keshav Maharaj", Runs=9, Balls=5, Fours=2 },
                new() { PlayerName="Virat Kohli", Dismissal="c Kagiso Rabada b Marco Jansen", Runs=76, Balls=59, Fours=6, Sixes=2 },
                new() { PlayerName="Rishabh Pant", Dismissal="c Quinton de Kock b Keshav Maharaj", Runs=0, Balls=2 },
                new() { PlayerName="Suryakumar Yadav", Dismissal="c Heinrich Klaasen b Kagiso Rabada", Runs=3, Balls=4 },
                new() { PlayerName="Axar Patel", Dismissal="run out (Quinton de Kock)", Runs=47, Balls=31, Fours=1, Sixes=4 },
                new() { PlayerName="Shivam Dube", Dismissal="c David Miller b Anrich Nortje", Runs=27, Balls=16, Fours=3, Sixes=1 },
                new() { PlayerName="Hardik Pandya", Dismissal="not out", Runs=5, Balls=2, Fours=1, NotOut=true },
                new() { PlayerName="Ravindra Jadeja", Dismissal="c Keshav Maharaj b Anrich Nortje", Runs=2, Balls=2, NotOut=false }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Marco Jansen", OversInBalls=24, RunsConceded=49, Wickets=1, Wides=1, NoBalls=1 },
                new() { PlayerName="Keshav Maharaj", OversInBalls=18, RunsConceded=23, Wickets=2 },
                new() { PlayerName="Kagiso Rabada", OversInBalls=24, RunsConceded=36, Wickets=1, Wides=2 },
                new() { PlayerName="Aiden Markram", OversInBalls=12, RunsConceded=16 },
                new() { PlayerName="Anrich Nortje", OversInBalls=24, RunsConceded=26, Wickets=2, Wides=2 },
                new() { PlayerName="Tabraiz Shamsi", OversInBalls=18, RunsConceded=26, Wides=1 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Reeza Hendricks", Dismissal="b Jasprit Bumrah", Runs=4, Balls=5, Fours=1 },
                new() { PlayerName="Quinton de Kock", Dismissal="c Kuldeep Yadav b Arshdeep Singh", Runs=39, Balls=31, Fours=4, Sixes=1 },
                new() { PlayerName="Aiden Markram", Dismissal="c Rishabh Pant b Arshdeep Singh", Runs=4, Balls=5, Fours=1 },
                new() { PlayerName="Tristan Stubbs", Dismissal="b Axar Patel", Runs=31, Balls=21, Fours=3, Sixes=1 },
                new() { PlayerName="Heinrich Klaasen", Dismissal="c Rishabh Pant b Hardik Pandya", Runs=52, Balls=27, Fours=2, Sixes=5 },
                new() { PlayerName="David Miller", Dismissal="c Suryakumar Yadav b Hardik Pandya", Runs=21, Balls=17, Fours=1, Sixes=1 },
                new() { PlayerName="Marco Jansen", Dismissal="b Jasprit Bumrah", Runs=2, Balls=4 },
                new() { PlayerName="Keshav Maharaj", Dismissal="not out", Runs=2, Balls=7, NotOut=true },
                new() { PlayerName="Kagiso Rabada", Dismissal="c Suryakumar Yadav b Hardik Pandya", Runs=4, Balls=3, Fours=1 },
                new() { PlayerName="Anrich Nortje", Dismissal="not out", Runs=1, Balls=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Arshdeep Singh", OversInBalls=24, RunsConceded=20, Wickets=2 },
                new() { PlayerName="Jasprit Bumrah", OversInBalls=24, RunsConceded=18, Wickets=2 },
                new() { PlayerName="Axar Patel", OversInBalls=24, RunsConceded=49, Wickets=1, Wides=2 },
                new() { PlayerName="Kuldeep Yadav", OversInBalls=24, RunsConceded=45 },
                new() { PlayerName="Hardik Pandya", OversInBalls=18, RunsConceded=20, Wickets=3, Wides=1, NoBalls=1 },
                new() { PlayerName="Ravindra Jadeja", OversInBalls=6, RunsConceded=12 }
            ]
        },
        new()
        {
            LevelNumber = 7,
            FirstInningsTeam = "New Zealand", FirstInningsRuns = 251, FirstInningsWickets = 7, FirstInningsExtras = 16, FirstInningsOvers = "50.0",
            SecondInningsTeam = "India", SecondInningsRuns = 254, SecondInningsWickets = 6, SecondInningsExtras = 8, SecondInningsOvers = "49.0",
            Result = "India won by 4 wickets",
            OfficialScorecardUrl = "https://www.icc-cricket.com/tournaments/champions-trophy-2025/matches/255197/india-vs-new-zealand?appview=true",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/112469/icc-champions-trophy-2025-final",
            FirstInningsBatting =
            [
                new() { PlayerName="Will Young", Dismissal="lbw b Varun Chakravarthy", Runs=15, Balls=23, Fours=2 },
                new() { PlayerName="Rachin Ravindra", Dismissal="b Kuldeep Yadav", Runs=37, Balls=29, Fours=4, Sixes=1 },
                new() { PlayerName="Kane Williamson", Dismissal="c and b Kuldeep Yadav", Runs=11, Balls=14, Fours=1 },
                new() { PlayerName="Daryl Mitchell", Dismissal="c Rohit Sharma b Mohammad Shami", Runs=63, Balls=101, Fours=3 },
                new() { PlayerName="Tom Latham", Dismissal="lbw b Ravindra Jadeja", Runs=14, Balls=30 },
                new() { PlayerName="Glenn Phillips", Dismissal="b Varun Chakravarthy", Runs=34, Balls=52, Fours=2, Sixes=1 },
                new() { PlayerName="Michael Bracewell", Dismissal="not out", Runs=53, Balls=40, Fours=3, Sixes=2, NotOut=true },
                new() { PlayerName="Mitchell Santner", Dismissal="run out (Virat Kohli/KL Rahul)", Runs=8, Balls=10, NotOut=false },
                new() { PlayerName="Nathan Smith", Dismissal="not out", Runs=0, Balls=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Mohammad Shami", OversInBalls=54, RunsConceded=74, Wickets=1, Wides=1 },
                new() { PlayerName="Hardik Pandya", OversInBalls=18, RunsConceded=30, Wides=3 },
                new() { PlayerName="Varun Chakravarthy", OversInBalls=60, RunsConceded=45, Wickets=2, Wides=3 },
                new() { PlayerName="Kuldeep Yadav", OversInBalls=60, RunsConceded=40, Wickets=2, Wides=1 },
                new() { PlayerName="Axar Patel", OversInBalls=48, RunsConceded=29, Wides=1 },
                new() { PlayerName="Ravindra Jadeja", OversInBalls=60, RunsConceded=30, Wickets=1 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Rohit Sharma", Dismissal="st Tom Latham b Rachin Ravindra", Runs=76, Balls=83, Fours=7, Sixes=3 },
                new() { PlayerName="Shubman Gill", Dismissal="c Glenn Phillips b Mitchell Santner", Runs=31, Balls=50, Sixes=1 },
                new() { PlayerName="Virat Kohli", Dismissal="lbw b Michael Bracewell", Runs=1, Balls=2 },
                new() { PlayerName="Shreyas Iyer", Dismissal="c Rachin Ravindra b Mitchell Santner", Runs=48, Balls=62, Fours=2, Sixes=2 },
                new() { PlayerName="Axar Patel", Dismissal="c Will O'Rourke b Michael Bracewell", Runs=29, Balls=40, Fours=1, Sixes=1 },
                new() { PlayerName="KL Rahul", Dismissal="not out", Runs=34, Balls=33, Fours=1, Sixes=1, NotOut=true },
                new() { PlayerName="Hardik Pandya", Dismissal="c and b Kyle Jamieson", Runs=18, Balls=18, Fours=1, Sixes=1 },
                new() { PlayerName="Ravindra Jadeja", Dismissal="not out", Runs=9, Balls=6, Fours=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Kyle Jamieson", OversInBalls=30, RunsConceded=24, Wickets=1, Wides=1 },
                new() { PlayerName="Will O'Rourke", OversInBalls=42, RunsConceded=56, Wides=3 },
                new() { PlayerName="Nathan Smith", OversInBalls=12, RunsConceded=22 },
                new() { PlayerName="Mitchell Santner", OversInBalls=60, RunsConceded=46, Wickets=2, Wides=1 },
                new() { PlayerName="Rachin Ravindra", OversInBalls=60, Maidens=1, RunsConceded=47, Wickets=1, Wides=1 },
                new() { PlayerName="Michael Bracewell", OversInBalls=60, Maidens=1, RunsConceded=28, Wickets=2 },
                new() { PlayerName="Glenn Phillips", OversInBalls=30, RunsConceded=31 }
            ]
        },
        new()
        {
            LevelNumber = 8,
            FirstInningsTeam = "Sri Lanka", FirstInningsRuns = 170, FirstInningsWickets = 6, FirstInningsExtras = 10, FirstInningsOvers = "20.0",
            SecondInningsTeam = "Pakistan", SecondInningsRuns = 147, SecondInningsWickets = 10, SecondInningsExtras = 14, SecondInningsOvers = "20.0",
            Result = "Sri Lanka won by 23 runs",
            OfficialScorecardUrl = "https://www.pcb.com.pk/asia-cup-2022/match/34029.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/51264/sl-vs-pak-final-asia-cup-2022",
            FirstInningsBatting =
            [
                new() { PlayerName="Pathum Nissanka", Dismissal="c Babar Azam b Haris Rauf", Runs=8, Balls=11, Fours=1 },
                new() { PlayerName="Kusal Mendis", Dismissal="b Naseem Shah", Runs=0, Balls=1 },
                new() { PlayerName="Dhananjaya de Silva", Dismissal="c and b Iftikhar Ahmed", Runs=28, Balls=21, Fours=4 },
                new() { PlayerName="Danushka Gunathilaka", Dismissal="b Haris Rauf", Runs=1, Balls=4 },
                new() { PlayerName="Bhanuka Rajapaksa", Dismissal="not out", Runs=71, Balls=45, Fours=6, Sixes=3, NotOut=true },
                new() { PlayerName="Dasun Shanaka", Dismissal="b Shadab Khan", Runs=2, Balls=3 },
                new() { PlayerName="Wanindu Hasaranga", Dismissal="c Mohammad Rizwan b Haris Rauf", Runs=36, Balls=21, Fours=5, Sixes=1 },
                new() { PlayerName="Chamika Karunaratne", Dismissal="not out", Runs=14, Balls=14, Sixes=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Naseem Shah", OversInBalls=24, RunsConceded=40, Wickets=1, Wides=1 },
                new() { PlayerName="Mohammad Hasnain", OversInBalls=24, RunsConceded=41, Wides=1 },
                new() { PlayerName="Haris Rauf", OversInBalls=24, RunsConceded=29, Wickets=3 },
                new() { PlayerName="Shadab Khan", OversInBalls=24, RunsConceded=28, Wickets=1 },
                new() { PlayerName="Iftikhar Ahmed", OversInBalls=18, RunsConceded=21, Wickets=1 },
                new() { PlayerName="Mohammad Nawaz", OversInBalls=6, RunsConceded=3 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Mohammad Rizwan", Dismissal="c Danushka Gunathilaka b Wanindu Hasaranga", Runs=55, Balls=49, Fours=4, Sixes=1 },
                new() { PlayerName="Babar Azam", Dismissal="c Dilshan Madushanka b Pramod Madushan", Runs=5, Balls=6 },
                new() { PlayerName="Fakhar Zaman", Dismissal="b Pramod Madushan", Runs=0, Balls=1 },
                new() { PlayerName="Iftikhar Ahmed", Dismissal="c Ashen Bandara b Pramod Madushan", Runs=32, Balls=31, Fours=2, Sixes=1 },
                new() { PlayerName="Mohammad Nawaz", Dismissal="c Pramod Madushan b Chamika Karunaratne", Runs=6, Balls=9 },
                new() { PlayerName="Khushdil Shah", Dismissal="c Maheesh Theekshana b Wanindu Hasaranga", Runs=2, Balls=4 },
                new() { PlayerName="Asif Ali", Dismissal="b Wanindu Hasaranga", Runs=0, Balls=1 },
                new() { PlayerName="Shadab Khan", Dismissal="c Danushka Gunathilaka b Maheesh Theekshana", Runs=8, Balls=6, Fours=1 },
                new() { PlayerName="Haris Rauf", Dismissal="b Chamika Karunaratne", Runs=13, Balls=9, Fours=1, Sixes=1 },
                new() { PlayerName="Naseem Shah", Dismissal="c Chamika Karunaratne b Pramod Madushan", Runs=4, Balls=2, Fours=1 },
                new() { PlayerName="Mohammad Hasnain", Dismissal="not out", Runs=8, Balls=4, Sixes=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Dilshan Madushanka", OversInBalls=18, RunsConceded=24, Wides=1, NoBalls=4 },
                new() { PlayerName="Maheesh Theekshana", OversInBalls=24, RunsConceded=25, Wickets=1, Wides=1 },
                new() { PlayerName="Pramod Madushan", OversInBalls=24, RunsConceded=34, Wickets=4, Wides=3, NoBalls=1 },
                new() { PlayerName="Wanindu Hasaranga", OversInBalls=24, RunsConceded=27, Wickets=3 },
                new() { PlayerName="Chamika Karunaratne", OversInBalls=24, RunsConceded=33, Wickets=2 },
                new() { PlayerName="Dhananjaya de Silva", OversInBalls=6, RunsConceded=4 }
            ]
        },
        new()
        {
            LevelNumber = 9,
            FirstInningsTeam = "India", FirstInningsRuns = 240, FirstInningsWickets = 10, FirstInningsExtras = 12, FirstInningsOvers = "50.0",
            SecondInningsTeam = "Australia", SecondInningsRuns = 241, SecondInningsWickets = 4, SecondInningsExtras = 18, SecondInningsOvers = "43.0",
            Result = "Australia won by 6 wickets",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-world-cup-2023/match/34931.html",
            CrossCheckUrl = "https://www.cricbuzz.com/live-cricket-scorecard/75651/ind-vs-aus-final-icc-cricket-world-cup-2023",
            FirstInningsBatting =
            [
                new() { PlayerName="Rohit Sharma", Dismissal="c Travis Head b Glenn Maxwell", Runs=47, Balls=31, Fours=4, Sixes=3 },
                new() { PlayerName="Shubman Gill", Dismissal="c Adam Zampa b Mitchell Starc", Runs=4, Balls=7 },
                new() { PlayerName="Virat Kohli", Dismissal="c Josh Inglis b Pat Cummins", Runs=54, Balls=63, Fours=4 },
                new() { PlayerName="Shreyas Iyer", Dismissal="c Josh Inglis b Pat Cummins", Runs=4, Balls=3, Fours=1 },
                new() { PlayerName="KL Rahul", Dismissal="c Josh Inglis b Mitchell Starc", Runs=66, Balls=107, Fours=1 },
                new() { PlayerName="Ravindra Jadeja", Dismissal="c Josh Inglis b Josh Hazlewood", Runs=9, Balls=22 },
                new() { PlayerName="Suryakumar Yadav", Dismissal="c Josh Inglis b Josh Hazlewood", Runs=18, Balls=28, Fours=1 },
                new() { PlayerName="Mohammed Shami", Dismissal="c Josh Inglis b Mitchell Starc", Runs=6, Balls=10, Fours=1 },
                new() { PlayerName="Jasprit Bumrah", Dismissal="lbw b Adam Zampa", Runs=1, Balls=3 },
                new() { PlayerName="Kuldeep Yadav", Dismissal="run out (Marnus Labuschagne/Pat Cummins)", Runs=10, Balls=18 },
                new() { PlayerName="Mohammed Siraj", Dismissal="not out", Runs=9, Balls=8, Fours=1, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Mitchell Starc", OversInBalls=60, RunsConceded=55, Wickets=3, Wides=3 },
                new() { PlayerName="Josh Hazlewood", OversInBalls=60, RunsConceded=60, Wickets=2, Wides=1 },
                new() { PlayerName="Glenn Maxwell", OversInBalls=36, RunsConceded=35, Wickets=1 },
                new() { PlayerName="Pat Cummins", OversInBalls=60, RunsConceded=34, Wickets=2, Wides=2 },
                new() { PlayerName="Adam Zampa", OversInBalls=60, RunsConceded=44, Wickets=1, Wides=1 },
                new() { PlayerName="Mitchell Marsh", OversInBalls=12, RunsConceded=5 },
                new() { PlayerName="Travis Head", OversInBalls=12, RunsConceded=4 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="David Warner", Dismissal="c Virat Kohli b Mohammed Shami", Runs=7, Balls=3, Fours=1 },
                new() { PlayerName="Travis Head", Dismissal="c Shubman Gill b Mohammed Siraj", Runs=137, Balls=120, Fours=15, Sixes=4 },
                new() { PlayerName="Mitchell Marsh", Dismissal="c KL Rahul b Jasprit Bumrah", Runs=15, Balls=15, Fours=1, Sixes=1 },
                new() { PlayerName="Steven Smith", Dismissal="lbw b Jasprit Bumrah", Runs=4, Balls=9, Fours=1 },
                new() { PlayerName="Marnus Labuschagne", Dismissal="not out", Runs=58, Balls=110, Fours=4, NotOut=true },
                new() { PlayerName="Glenn Maxwell", Dismissal="not out", Runs=2, Balls=1, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Jasprit Bumrah", OversInBalls=54, Maidens=2, RunsConceded=43, Wickets=2 },
                new() { PlayerName="Mohammed Shami", OversInBalls=42, Maidens=1, RunsConceded=47, Wickets=1, Wides=3 },
                new() { PlayerName="Ravindra Jadeja", OversInBalls=60, RunsConceded=43, Wides=1 },
                new() { PlayerName="Kuldeep Yadav", OversInBalls=60, RunsConceded=56 },
                new() { PlayerName="Mohammed Siraj", OversInBalls=42, RunsConceded=45, Wickets=1 }
            ]
        },
        new()
        {
            LevelNumber = 11,
            FirstInningsTeam = "India", FirstInningsRuns = 151, FirstInningsWickets = 7, FirstInningsExtras = 12, FirstInningsOvers = "20.0",
            SecondInningsTeam = "Pakistan", SecondInningsRuns = 152, SecondInningsWickets = 0, SecondInningsExtras = 5, SecondInningsOvers = "17.5",
            Result = "Pakistan won by 10 wickets",
            OfficialScorecardUrl = "https://www.pcb.com.pk/icc-mens-t20-world-cup-202122/match/33528.html",
            CrossCheckUrl = "https://m.cricbuzz.com/live-cricket-scorecard/38051/16th-match-super-12-group-2-icc-mens-t20-world-cup-2021",
            FirstInningsBatting =
            [
                new() { PlayerName="KL Rahul", Dismissal="b Shaheen Shah Afridi", Runs=3, Balls=8 },
                new() { PlayerName="Rohit Sharma", Dismissal="lbw b Shaheen Shah Afridi", Runs=0, Balls=1 },
                new() { PlayerName="Virat Kohli", Dismissal="c Mohammad Rizwan b Shaheen Shah Afridi", Runs=57, Balls=49, Fours=5, Sixes=1 },
                new() { PlayerName="Suryakumar Yadav", Dismissal="c Mohammad Rizwan b Hasan Ali", Runs=11, Balls=8, Fours=1, Sixes=1 },
                new() { PlayerName="Rishabh Pant", Dismissal="c and b Shadab Khan", Runs=39, Balls=30, Fours=2, Sixes=2 },
                new() { PlayerName="Ravindra Jadeja", Dismissal="c Mohammad Nawaz b Hasan Ali", Runs=13, Balls=13, Fours=1 },
                new() { PlayerName="Hardik Pandya", Dismissal="c Babar Azam b Haris Rauf", Runs=11, Balls=8, Fours=2 },
                new() { PlayerName="Bhuvneshwar Kumar", Dismissal="not out", Runs=5, Balls=4, NotOut=true },
                new() { PlayerName="Mohammad Shami", Dismissal="not out", Runs=0, Balls=0, NotOut=true }
            ],
            FirstInningsBowling =
            [
                new() { PlayerName="Shaheen Shah Afridi", OversInBalls=24, RunsConceded=31, Wickets=3, Wides=1, NoBalls=1 },
                new() { PlayerName="Imad Wasim", OversInBalls=12, RunsConceded=10 },
                new() { PlayerName="Hasan Ali", OversInBalls=24, RunsConceded=44, Wickets=2 },
                new() { PlayerName="Shadab Khan", OversInBalls=24, RunsConceded=22, Wickets=1, Wides=1 },
                new() { PlayerName="Mohammad Hafeez", OversInBalls=12, RunsConceded=12 },
                new() { PlayerName="Haris Rauf", OversInBalls=24, RunsConceded=25, Wickets=1, Wides=2 }
            ],
            SecondInningsBatting =
            [
                new() { PlayerName="Mohammad Rizwan", Dismissal="not out", Runs=79, Balls=55, Fours=6, Sixes=3, NotOut=true },
                new() { PlayerName="Babar Azam", Dismissal="not out", Runs=68, Balls=52, Fours=6, Sixes=2, NotOut=true }
            ],
            SecondInningsBowling =
            [
                new() { PlayerName="Bhuvneshwar Kumar", OversInBalls=18, RunsConceded=25, Wides=3 },
                new() { PlayerName="Mohammad Shami", OversInBalls=23, RunsConceded=43 },
                new() { PlayerName="Jasprit Bumrah", OversInBalls=18, RunsConceded=22 },
                new() { PlayerName="Varun Chakravarthy", OversInBalls=24, RunsConceded=33, Wides=1 },
                new() { PlayerName="Ravindra Jadeja", OversInBalls=24, RunsConceded=28 }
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
