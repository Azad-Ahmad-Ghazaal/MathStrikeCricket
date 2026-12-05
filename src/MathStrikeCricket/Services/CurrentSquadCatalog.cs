using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Dated, format-specific squads transcribed from the latest official announcements
/// verified for this project on 6 December 2026. A later announcement must replace
/// the relevant snapshot rather than silently mixing formats or dates.
/// </summary>
public static class CurrentSquadCatalog
{
    private static readonly IReadOnlyList<TeamSquadSnapshot> Snapshots =
    [
        new()
        {
            TeamName = "India",
            Format = CricketFormat.ODI,
            AnnouncementDate = new DateOnly(2026, 12, 4),
            SourceUrl = "https://www.icc-cricket.com/news/india-announce-white-ball-squads-for-sri-lanka-series",
            Players =
            [
                new() { Name = "Shubman Gill", Role = "Batter / Captain" },
                new() { Name = "Rohit Sharma", Role = "Batter" },
                new() { Name = "Virat Kohli", Role = "Batter" },
                new() { Name = "Shreyas Iyer", Role = "Batter" },
                new() { Name = "KL Rahul", Role = "Wicketkeeper-batter" },
                new() { Name = "Ishan Kishan", Role = "Wicketkeeper-batter" },
                new() { Name = "Ruturaj Gaikwad", Role = "Batter" },
                new() { Name = "Washington Sundar", Role = "All-rounder" },
                new() { Name = "Ravindra Jadeja", Role = "All-rounder" },
                new() { Name = "Nitish Kumar Reddy", Role = "All-rounder" },
                new() { Name = "Kuldeep Yadav", Role = "Bowler" },
                new() { Name = "Jasprit Bumrah", Role = "Bowler" },
                new() { Name = "Arshdeep Singh", Role = "Bowler" },
                new() { Name = "Gurnoor Brar", Role = "Bowler" },
                new() { Name = "Mohammed Siraj", Role = "Bowler" }
            ]
        },
        new()
        {
            TeamName = "India",
            Format = CricketFormat.T20I,
            AnnouncementDate = new DateOnly(2026, 12, 4),
            SourceUrl = "https://www.icc-cricket.com/news/india-announce-white-ball-squads-for-sri-lanka-series",
            Players =
            [
                new() { Name = "Shreyas Iyer", Role = "Batter / Captain" },
                new() { Name = "Abhishek Sharma", Role = "All-rounder" },
                new() { Name = "Vaibhav Sooryavanshi", Role = "Batter" },
                new() { Name = "Tilak Varma", Role = "Batter" },
                new() { Name = "Axar Patel", Role = "All-rounder" },
                new() { Name = "Shahbaz Ahmed", Role = "All-rounder" },
                new() { Name = "Naman Dhir", Role = "All-rounder" },
                new() { Name = "Shivam Dube", Role = "All-rounder" },
                new() { Name = "Ishan Kishan", Role = "Wicketkeeper-batter" },
                new() { Name = "Prabhsimran Singh", Role = "Wicketkeeper-batter" },
                new() { Name = "Varun Chakaravarthy", Role = "Bowler" },
                new() { Name = "Arshdeep Singh", Role = "Bowler" },
                new() { Name = "Prince Yadav", Role = "Bowler" },
                new() { Name = "Mohammed Siraj", Role = "Bowler" },
                new() { Name = "Gurnoor Brar", Role = "Bowler" }
            ]
        },
        new()
        {
            TeamName = "Pakistan",
            Format = CricketFormat.T20I,
            AnnouncementDate = new DateOnly(2026, 10, 5),
            SourceUrl = "https://www.pcb.com.pk/press-release-detail/pakistan-squads-announced-for-sri-lanka-t20is-and-odi-tri-series.html",
            Players =
            [
                new() { Name = "Sahibzada Farhan", Role = "Batter / Captain" },
                new() { Name = "Abdul Samad", Role = "Batter" },
                new() { Name = "Abrar Ahmed", Role = "Bowler" },
                new() { Name = "Arafat Minhas", Role = "All-rounder" },
                new() { Name = "Fakhar Zaman", Role = "Batter" },
                new() { Name = "Hasan Nawaz", Role = "Batter" },
                new() { Name = "Khawaja Nafay", Role = "Wicketkeeper-batter" },
                new() { Name = "Maaz Sadaqat", Role = "All-rounder" },
                new() { Name = "Mohammad Salman Mirza", Role = "Bowler" },
                new() { Name = "Muhammad Imran Randhawa", Role = "All-rounder" },
                new() { Name = "Naseem Shah", Role = "Bowler" },
                new() { Name = "Razaullah", Role = "Bowler" },
                new() { Name = "Saim Ayub", Role = "All-rounder" },
                new() { Name = "Shadab Khan", Role = "All-rounder" },
                new() { Name = "Sufiyan Moqim", Role = "Bowler" }
            ]
        },
        new()
        {
            TeamName = "Pakistan",
            Format = CricketFormat.ODI,
            AnnouncementDate = new DateOnly(2026, 10, 5),
            SourceUrl = "https://www.pcb.com.pk/press-release-detail/pakistan-squads-announced-for-sri-lanka-t20is-and-odi-tri-series.html",
            Players =
            [
                new() { Name = "Shaheen Shah Afridi", Role = "Bowler / Captain" },
                new() { Name = "Abrar Ahmed", Role = "Bowler" },
                new() { Name = "Arafat Minhas", Role = "All-rounder" },
                new() { Name = "Babar Azam", Role = "Batter" },
                new() { Name = "Faheem Ashraf", Role = "All-rounder" },
                new() { Name = "Fakhar Zaman", Role = "Batter" },
                new() { Name = "Haris Rauf", Role = "Bowler" },
                new() { Name = "Hasan Nawaz", Role = "Batter" },
                new() { Name = "Muhammad Ghazi Ghori", Role = "Wicketkeeper-batter" },
                new() { Name = "Naseem Shah", Role = "Bowler" },
                new() { Name = "Razaullah", Role = "Bowler" },
                new() { Name = "Saad Baig", Role = "Wicketkeeper-batter" },
                new() { Name = "Saim Ayub", Role = "All-rounder" },
                new() { Name = "Salman Ali Agha", Role = "All-rounder" },
                new() { Name = "Shadab Khan", Role = "All-rounder" },
                new() { Name = "Sufiyan Moqim", Role = "Bowler" }
            ]
        }
    ];

    public static IReadOnlyList<TeamSquadSnapshot> GetSnapshots()
    {
        foreach (TeamSquadSnapshot snapshot in Snapshots)
            snapshot.Validate();

        return Snapshots;
    }

    public static TeamSquadSnapshot GetSquad(string teamName, CricketFormat format) =>
        GetSnapshots().Single(snapshot =>
            snapshot.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase) &&
            snapshot.Format == format);
}