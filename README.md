# MathStrike Cricket

**MathStrike Cricket** is an offline-first C# Windows Forms cricket game. A player solves a maths question to earn the chance to choose a batting shot. The game combines cricket innings, team management, scorecards, and a level-based campaign.

## Technology

- C# with .NET 8
- Windows Forms desktop UI (Windows x64)
- Visual Studio solution: `MathStrikeCricket.sln`
- Local question generation and local JSON persistence
- xUnit automated tests

## Game flow

1. Select an available campaign level. The first five levels are initially unlocked.
2. Review the fixture and configure difficulty, innings overs, and batting/bowling powerplay overs.
3. Select the Playing XI for both teams, arrange the batting order, and assign captain and wicketkeeper.
4. Conduct the toss and choose whether the toss-winning side bats or bowls first.
5. Answer timed maths questions, then choose a shot when the answer is correct.
6. Complete the chase to see the result and both innings scorecards.

The next batch of five levels unlocks only after every level in the current batch has been completed. Campaign progress is stored locally on the computer.

## Cricket and maths mechanics

- Difficulty choices: Easy, Hard, and Expert. Powerplay phases can adjust question difficulty.
- Correct answers enable batting shot selection; shot risk and player skill affect the outcome.
- Wrong answers can result in a wicket, except on a free hit.
- Skipped or timed-out questions result in a dot ball.
- Wides and no-balls are supported. Extras do not consume a legal delivery; a no-ball grants a free hit.
- Live innings totals, wickets, legal overs, run rate, target, required runs, and required run rate.
- Batter statistics: runs, balls faced, fours, sixes, strike rate, and dismissal.
- Bowler statistics: overs, runs conceded, wickets, and economy.
- Strike rotation, new-batter progression, bowler rotation, and over-end changes.
- Static cricket-pitch illustration only: no 3D environment, player characters, or character animations.

## Local data

The application stores data under the current Windows user's Local Application Data folder:

- `MathStrikeCricket/level-progress.json` — completed campaign levels.
- `MathStrikeCricket/custom-players.json` — players added to team squads.

Math questions are generated locally. The core game does not require an internet connection after installation.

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

The current automated suite contains 32 tests covering scoring, delivery rules, innings scorecard consistency, campaign unlocking, and fixture/team availability.

## Publish a self-contained Windows x64 executable

```powershell
dotnet publish src/MathStrikeCricket/MathStrikeCricket.csproj --configuration Release --runtime win-x64 --self-contained true /p:PublishSingleFile=true
```

The GitHub Actions workflow also builds and publishes the Windows x64 application. Open the repository's **Actions** tab, select the successful **Windows build** run, and download the `MathStrikeCricket-Windows-x64` artifact.

## Repository layout

- `src/MathStrikeCricket/Forms` — main game flow, player selection, and match-condition forms.
- `src/MathStrikeCricket/Models` — teams, players, match settings, levels, questions, and game enums.
- `src/MathStrikeCricket/Services` — innings scoring, delivery rules, question generation, shot resolution, team catalog, and campaign progress.
- `src/MathStrikeCricket/Controls` — custom-drawn static cricket pitch panel.
- `tests/MathStrikeCricket.Tests` — automated regression tests.
- `.github/workflows` — Windows build/publish and automated test workflows.

## Verification note

The latest `development` commit was built and published successfully by GitHub Actions, and all 32 automated tests passed. Automated build and unit tests do not replace a final hands-on playthrough on the target Windows PC; test the downloaded executable on the submission computer before presenting it.
