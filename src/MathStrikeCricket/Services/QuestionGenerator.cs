using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Creates arithmetic questions locally; no network or account is required.
/// </summary>
public sealed class QuestionGenerator
{
    private readonly Random _random = new();

    public (string Text, int Answer) Create(DifficultyLevel difficulty)
    {
        int min = difficulty switch
        {
            DifficultyLevel.Easy => 1,
            DifficultyLevel.Medium => 5,
            DifficultyLevel.Hard => 10,
            _ => 15
        };

        int max = difficulty switch
        {
            DifficultyLevel.Easy => 12,
            DifficultyLevel.Medium => 40,
            DifficultyLevel.Hard => 100,
            _ => 250
        };

        int a = _random.Next(min, max + 1);
        int b = _random.Next(min, max + 1);
        string[] operations = difficulty == DifficultyLevel.Easy
            ? ["+", "-"]
            : ["+", "-", "×"];

        string operation = operations[_random.Next(operations.Length)];
        int answer = operation switch
        {
            "+" => a + b,
            "-" => a - b,
            _ => a * b
        };

        // Keep subtraction questions non-negative and multiplication readable.
        if (operation == "-" && answer < 0)
        {
            (a, b) = (b, a);
            answer = a - b;
        }

        return ($"{a} {operation} {b} = ?", answer);
    }
}
