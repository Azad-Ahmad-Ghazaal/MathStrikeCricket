using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Supplies starter teams and fictional sample squad members.
/// The roster is deliberately data-driven so real/custom squads can be added later.
/// </summary>
public static class TeamCatalog
{
    private static readonly string[] Roles =
        ["Batter", "Batter", "All-rounder", "Bowler", "Bowler", "Wicketkeeper"];

    public static IReadOnlyList<Team> GetTeams()
    {
        string[][] names =
        [
            ["A. Khan", "M. Raza", "S. Malik", "H. Shah", "U. Farooq", "Z. Ahmed", "R. Iqbal", "F. Ali", "D. Hussain", "B. Tariq", "N. Abbas", "K. Javed", "O. Saeed", "Y. Qureshi", "I. Noor"],
            ["A. Sharma", "R. Verma", "K. Patel", "S. Mehta", "V. Rao", "N. Singh", "P. Das", "M. Iyer", "D. Kumar", "T. Joshi", "H. Nair", "A. Bose", "R. Gill", "S. Reddy", "J. Menon"],
            ["J. Smith", "L. Brown", "M. Wilson", "D. Taylor", "C. Martin", "O. White", "H. Clark", "G. Lewis", "B. Walker", "A. Hall", "T. Young", "R. King", "E. Scott", "N. Green", "P. Adams"],
            ["W. de Silva", "K. Perera", "D. Fernando", "A. Jayasuriya", "M. Bandara", "C. Samarawickrama", "R. Gunasekara", "T. Madushanka", "N. Kumara", "S. Lakshan", "P. Herath", "I. Mendis", "L. Jayawardene", "H. Silva", "B. Karunaratne"]
        ];

        string[] countries = ["Pakistan", "India", "Australia", "Sri Lanka"];
        string[] codes = ["PAK", "IND", "AUS", "SL"];

        return countries.Select((country, teamIndex) =>
            new Team(country, codes[teamIndex],
                names[teamIndex].Select((name, playerIndex) =>
                    new Player(name, Roles[playerIndex % Roles.Length], 65 + (playerIndex * 3 % 31)))))
            .ToList();
    }
}
