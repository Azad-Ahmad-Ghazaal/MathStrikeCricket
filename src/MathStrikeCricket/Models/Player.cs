namespace MathStrikeCricket.Models;

/// <summary>
/// Represents one selectable player in a national or custom team squad.
/// </summary>
public sealed class Player
{
    public string Name { get; }
    public string Role { get; }
    public int SkillRating { get; }

    public Player(string name, string role, int skillRating)
    {
        Name = name;
        Role = role;
        SkillRating = Math.Clamp(skillRating, 1, 100);
    }

    public override string ToString() => $"{Name} ({Role})";
}
