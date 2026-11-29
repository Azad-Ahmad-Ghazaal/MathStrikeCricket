using MathStrikeCricket.Models;
using System.Text.Json;

namespace MathStrikeCricket.Services;

/// <summary>Provides starter teams; their squads can be extended from the team-selection screen.</summary>
public static class TeamCatalog
{
    private static readonly string[] Roles =
        ["Batter", "Batter", "All-rounder", "Bowler", "Bowler", "Wicketkeeper"];
    private static List<Team>? _teams;
    private static readonly string RosterFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MathStrikeCricket", "custom-players.json");

    public static IReadOnlyList<Team> GetTeams()
    {
        if (_teams is not null) LoadSavedPlayers();
        return _teams.AsReadOnly();

        string[][] names =
        [
            ["A. Khan", "M. Raza", "S. Malik", "H. Shah", "U. Farooq", "Z. Ahmed", "R. Iqbal", "F. Ali", "D. Hussain", "B. Tariq", "N. Abbas", "K. Javed", "O. Saeed", "Y. Qureshi", "I. Noor"],
            ["A. Sharma", "R. Verma", "K. Patel", "S. Mehta", "V. Rao", "N. Singh", "P. Das", "M. Iyer", "D. Kumar", "T. Joshi", "H. Nair", "A. Bose", "R. Gill", "S. Reddy", "J. Menon"],
            ["J. Smith", "L. Brown", "M. Wilson", "D. Taylor", "C. Martin", "O. White", "H. Clark", "G. Lewis", "B. Walker", "A. Hall", "T. Young", "R. King", "E. Scott", "N. Green", "P. Adams"],
            ["W. de Silva", "K. Perera", "D. Fernando", "A. Jayasuriya", "M. Bandara", "C. Samarawickrama", "R. Gunasekara", "T. Madushanka", "N. Kumara", "S. Lakshan", "P. Herath", "I. Mendis", "L. Jayawardene", "H. Silva", "B. Karunaratne"]
        ];
        string[] countries = ["Pakistan", "India", "Australia", "Sri Lanka"];
        string[] codes = ["PAK", "IND", "AUS", "SL"];

        _teams = countries.Select((country, teamIndex) =>
            new Team(country, codes[teamIndex],
                names[teamIndex].Select((name, playerIndex) =>
                    new Player(name, Roles[playerIndex % Roles.Length], 65 + (playerIndex * 3 % 31)))))
            .ToList();
        return _teams.AsReadOnly();
    }
}
