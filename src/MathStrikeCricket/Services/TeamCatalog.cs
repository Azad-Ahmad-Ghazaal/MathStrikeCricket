using MathStrikeCricket.Models;
using System.Text.Json;

namespace MathStrikeCricket.Services;

/// <summary>Provides starter teams and persists user-added players in local app data.</summary>
public static class TeamCatalog
{
    private static readonly string[] Roles =
        ["Batter", "Batter", "All-rounder", "Bowler", "Bowler", "Wicketkeeper"];
    private static List<Team>? _teams;
    private static bool _savedPlayersLoaded;
    private static readonly string RosterFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MathStrikeCricket", "custom-players.json");

    public static IReadOnlyList<Team> GetTeams()
    {
        if (_teams is null)
        {
            string[][] names =
            [
                ["A. Khan", "M. Raza", "S. Malik", "H. Shah", "U. Farooq", "Z. Ahmed", "R. Iqbal", "F. Ali", "D. Hussain", "B. Tariq", "N. Abbas", "K. Javed", "O. Saeed", "Y. Qureshi", "I. Noor"],
                ["A. Sharma", "R. Verma", "K. Patel", "S. Mehta", "V. Rao", "N. Singh", "P. Das", "M. Iyer", "D. Kumar", "T. Joshi", "H. Nair", "A. Bose", "R. Gill", "S. Reddy", "J. Menon"],
                ["J. Smith", "L. Brown", "M. Wilson", "D. Taylor", "C. Martin", "O. White", "H. Clark", "G. Lewis", "B. Walker", "A. Hall", "T. Young", "R. King", "E. Scott", "N. Green", "P. Adams"],
                ["W. de Silva", "K. Perera", "D. Fernando", "A. Jayasuriya", "M. Bandara", "C. Samarawickrama", "R. Gunasekara", "T. Madushanka", "N. Kumara", "S. Lakshan", "P. Herath", "I. Mendis", "L. Jayawardene", "H. Silva", "B. Karunaratne"],
                ["J. Anderson", "M. Hales", "J. Root", "B. Stokes", "J. Buttler", "H. Brook", "L. Livingstone", "S. Curran", "C. Woakes", "A. Rashid", "M. Wood", "O. Pope", "S. Bairstow", "R. Topley", "M. Ali"],
                ["T. de Zorzi", "A. Markram", "R. van der Dussen", "H. Klaasen", "D. Miller", "A. Phehlukwayo", "M. Jansen", "K. Rabada", "A. Nortje", "K. Maharaj", "L. Ngidi", "Q. de Kock", "T. Bavuma", "W. Mulder", "G. Coetzee"],
                ["D. Conway", "F. Allen", "K. Williamson", "D. Mitchell", "T. Latham", "G. Phillips", "M. Santner", "M. Bracewell", "T. Southee", "T. Boult", "L. Ferguson", "R. Ravindra", "I. Sodhi", "H. Nicholls", "W. Young"]
            ];
            string[] countries = ["Pakistan", "India", "Australia", "Sri Lanka", "England", "South Africa", "New Zealand"];
            string[] codes = ["PAK", "IND", "AUS", "SL", "ENG", "SA", "NZ"];

            _teams = countries.Select((country, teamIndex) =>
                new Team(country, codes[teamIndex],
                    names[teamIndex].Select((name, playerIndex) =>
                        new Player(name, Roles[playerIndex % Roles.Length], 65 + (playerIndex * 3 % 31)))))
                .ToList();
        }

        if (!_savedPlayersLoaded)
        {
            LoadSavedPlayers();
            _savedPlayersLoaded = true;
        }
        return _teams.AsReadOnly();
    }

    /// <summary>Adds a squad member and saves the custom roster for future sessions.</summary>
    public static bool AddPlayer(Team team, Player player)
    {
        _ = GetTeams();
        if (!team.AddPlayer(player)) return false;

        Directory.CreateDirectory(Path.GetDirectoryName(RosterFile)!);
        List<SavedPlayer> saved = File.Exists(RosterFile)
            ? JsonSerializer.Deserialize<List<SavedPlayer>>(File.ReadAllText(RosterFile)) ?? []
            : [];
        saved.Add(new SavedPlayer(team.Name, player.Name, player.Role, player.SkillRating));
        File.WriteAllText(RosterFile, JsonSerializer.Serialize(saved, new JsonSerializerOptions { WriteIndented = true }));
        return true;
    }

    /// <summary>Restores previously registered players without duplicating them.</summary>
    private static void LoadSavedPlayers()
    {
        if (_teams is null || !File.Exists(RosterFile)) return;
        try
        {
            List<SavedPlayer> saved = JsonSerializer.Deserialize<List<SavedPlayer>>(File.ReadAllText(RosterFile)) ?? [];
            foreach (SavedPlayer entry in saved)
            {
                Team? team = _teams.FirstOrDefault(candidate => candidate.Name == entry.TeamName);
                team?.AddPlayer(new Player(entry.Name, entry.Role, entry.SkillRating));
            }
        }
        catch (JsonException)
        {
            // Ignore a damaged custom roster rather than preventing the game from opening.
        }
    }

    private sealed record SavedPlayer(string TeamName, string Name, string Role, int SkillRating);
}
