using System.Text.Json;

namespace MathStrikeCricket.Services;

/// <summary>
/// Stores completed campaign levels on this computer. The next batch of five
/// becomes available only after all five levels in the current batch are completed.
/// </summary>
public static class LevelProgressStore
{
    private static readonly string ProgressFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MathStrikeCricket", "level-progress.json");

    /// <summary>Returns a snapshot of completed level numbers.</summary>
    public static IReadOnlySet<int> GetCompletedLevels()
    {
        try
        {
            if (!File.Exists(ProgressFile)) return new HashSet<int>();
            int[] saved = JsonSerializer.Deserialize<int[]>(File.ReadAllText(ProgressFile)) ?? [];
            return saved.Where(level => level > 0).ToHashSet();
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            // A damaged save must not prevent the game from opening.
            return new HashSet<int>();
        }
    }

    /// <summary>Marks a level complete after its full two-innings match has ended.</summary>
    public static void MarkCompleted(int levelNumber)
    {
        if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
        HashSet<int> completed = GetCompletedLevels().ToHashSet();
        if (!completed.Add(levelNumber)) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ProgressFile)!);
            File.WriteAllText(ProgressFile, JsonSerializer.Serialize(
                completed.OrderBy(level => level).ToArray(),
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException)
        {
            // Keep the match playable if local progress cannot be written.
        }
        catch (UnauthorizedAccessException)
        {
            // Keep the match playable if local progress cannot be written.
        }
    }
}
