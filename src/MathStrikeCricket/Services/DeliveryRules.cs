using MathStrikeCricket.Models;

namespace MathStrikeCricket.Services;

/// <summary>
/// Applies the maths-question version of cricket delivery rules.
/// This class has no UI dependency and can be tested independently.
/// </summary>
public sealed class DeliveryRules
{
    public bool IsFreeHitPending { get; private set; }
    public int RunsFromNoBalls { get; private set; }
    public int NoBallsRemaining { get; private set; }

    public DeliveryRules(int noBallChances)
    {
        if (noBallChances < 0)
            throw new ArgumentOutOfRangeException(nameof(noBallChances));
        NoBallsRemaining = noBallChances;
    }

    /// <summary>
    /// Applies a no-ball event: award one extra run, do not consume a legal ball,
    /// and make the next question a free hit.
    /// </summary>
    public bool TryRegisterNoBall()
    {
        if (NoBallsRemaining <= 0)
            return false;

        NoBallsRemaining--;
        RunsFromNoBalls++;
        IsFreeHitPending = true;
        return true;
    }

    /// <summary>Consumes and returns the pending free-hit state for the current delivery.</summary>
    public bool ConsumeFreeHit()
    {
        bool wasFreeHit = IsFreeHitPending;
        IsFreeHitPending = false;
        return wasFreeHit;
    }

    /// <summary>
    /// Resolves a question attempt. A free-hit delivery still needs a correct answer
    /// to score; a wrong answer or skip cannot dismiss the batter on that delivery.
    /// </summary>
    public QuestionAttemptResult Resolve(
        QuestionAttemptType attempt,
        QuestionShotType shotType)
    {
        bool wasFreeHit = IsFreeHitPending;
        IsFreeHitPending = false;

        if (attempt == QuestionAttemptType.Correct)
        {
            int runs = shotType switch
            {
                QuestionShotType.Single => 1,
                QuestionShotType.Double => 2,
                QuestionShotType.Four => 4,
                QuestionShotType.Six => 6,
                _ => 0
            };

            return new QuestionAttemptResult(
                attempt, runs, false, true, wasFreeHit,
                wasFreeHit ? $"Free hit! Correct answer: {runs} run(s)." : $"Correct! {runs} run(s).");
        }

        if (wasFreeHit)
        {
            string freeHitMessage = attempt == QuestionAttemptType.Skipped
                ? "Free hit skipped: dot ball, no wicket."
                : "Free hit missed: no runs and no wicket.";
            return new QuestionAttemptResult(attempt, 0, false, true, true, freeHitMessage);
        }

        if (attempt == QuestionAttemptType.Skipped || attempt == QuestionAttemptType.TimedOut)
        {
            return new QuestionAttemptResult(
                attempt, 0, false, true, false,
                attempt == QuestionAttemptType.Skipped ? "Skipped: dot ball." : "Time up: dot ball.");
        }

        return new QuestionAttemptResult(
            attempt, 0, true, true, false, "Wrong answer: wicket!");
    }
}