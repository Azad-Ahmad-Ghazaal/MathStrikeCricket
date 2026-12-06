# MathStrike Cricket

**MathStrike Cricket** is an offline-first, question-based cricket challenge game built with C# and Windows Forms. The player solves maths questions to influence a cricket match. The game focuses on questions, the timer, and the score — not on controlling animated cricket players.

## Technology

- C# with .NET 8
- Windows Forms desktop application (Windows x64)
- Visual Studio solution: `MathStrikeCricket.sln`
- Locally generated maths questions
- Local JSON storage for campaign progress
- xUnit automated tests

## Campaign

1. Select a historical match level from the campaign.
2. The first five levels are unlocked initially.
3. Complete all five levels in the current batch to unlock the next five.
4. Select the difficulty: Easy, Hard, or Expert.
5. Start the challenge and answer the questions before time runs out.

Campaign progress is saved locally on the computer. A completed level remains marked as completed.

## Question and scoring rules

Each question starts with a 60-second allowance.

- **Batting challenge:** every question represents one legal ball. Correct answers earn the question's assigned 1, 2, 4 or 6 runs; incorrect answers cost a wicket; timeout or skip is a dot ball.
- **Bowling challenge:** one harder question represents two legal balls (the answer resolves one delivery and the second is simulated as a dot ball), so bowling uses roughly half as many questions as batting. A correct answer takes a wicket; an incorrect answer gives the batting side 2 runs; timeout gives 1 run.
- There are no shot-selection, delivery, player-control, pitch-movement, or character-animation mechanics.

### Time bank

- Answering before the 60-second allowance ends saves the unused seconds.
- If a later question reaches its 60-second limit, saved seconds are used as extra time.
- The time bank carries across both innings of the match.
- The bank resets when a new level starts.

### Level 11 — 2021 T20 World Cup: India vs Pakistan

Level 11 uses a multi-phase match plan:
- Pakistan bowling questions continue until India lose four wickets.
- The remaining first-innings overs are automatically simulated while preserving the player's earned runs and wickets.
- Pakistan then faces batting questions for the opening 12 legal balls.
- The middle overs are automatically simulated to the late-match checkpoint.
- Batting questions return for the final pressure phase.
- The final result depends on the player's answers; the match outcome is not pre-decided.

## Offline data

The game includes a shuffled 400-question offline bank: 100 Physics, 100 Trigonometry and other Maths, 100 Algebra, and 100 Basic Maths questions. Conceptual and numerical questions are mixed. Questions do not repeat until the eligible difficulty pool is exhausted.

Campaign progress is stored under the current Windows user's Local Application Data folder:

- `MathStrikeCricket/level-progress.json` — completed campaign levels.

## Build and run on Windows

Install the .NET 8 SDK, then run these commands from the repository root:

```powershell
dotnet restore MathStrikeCricket.sln
dotnet build MathStrikeCricket.sln --configuration Release
dotnet run --project src/MathStrikeCricket/MathStrikeCricket.csproj
```

## Run automated tests

```powershell
dotnet test tests/MathStrikeCricket.Tests/MathStrikeCricket.Tests.csproj --configuration Release
```

## Download the Windows x64 build

The GitHub Actions **Windows build** workflow publishes a self-contained Windows x64 application. Open the repository's **Actions** tab, select a successful **Windows build** run, and download the `MathStrikeCricket-Windows-x64` artifact. Extract the artifact and keep the published files together in the same folder before launching `MathStrikeCricket.exe`.

## Repository layout

- `src/MathStrikeCricket/Forms` — Windows Forms screens and main match flow.
- `src/MathStrikeCricket/Models` — match, team, question, and campaign models.
- `src/MathStrikeCricket/Services` — question generation, scoring, match phases, and campaign progress.
- `tests/MathStrikeCricket.Tests` — automated regression tests.
- `.github/workflows` — Windows build and automated test workflows.

## Verification

The `development` branch's latest commit is built and published by GitHub Actions. The Windows build and scoring test workflows both passed for commit `da3fc3d`. Automated tests verify code behaviour; a final hands-on playthrough on the target Windows PC is still recommended before submission.
