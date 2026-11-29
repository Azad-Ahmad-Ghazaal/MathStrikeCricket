# MathStrike Cricket

A C# Windows Forms cricket game in which players solve maths questions to unlock batting shots.

## Development

- Branch: `development`
- Platform: Windows desktop
- Framework: .NET 8 Windows Forms
- Project: `src/MathStrikeCricket/MathStrikeCricket.csproj`

## Build on Windows

Install the .NET 8 SDK, then run:

```powershell
dotnet restore src/MathStrikeCricket/MathStrikeCricket.csproj
dotnet build src/MathStrikeCricket/MathStrikeCricket.csproj -c Release
dotnet run --project src/MathStrikeCricket/MathStrikeCricket.csproj
```

## Publish a Windows executable

```powershell
dotnet publish src/MathStrikeCricket/MathStrikeCricket.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

## Current milestone

- Team selection, toss, and batting/bowling choice
- Squad player registration with local persistence in the user's AppData folder
- Playing XI selection, batting-order arrangement, captain, and wicketkeeper assignment
- Configurable opening batting-advantage and closing bowling-advantage overs
- Powerplay-aware question difficulty: easier questions in the batting phase and harder questions in the bowling phase
- Timed maths questions and batting shot selection, with batter/bowler skill affecting scoring and wicket risk
- Live striker/non-striker rotation, batting-order progression, bowler rotation, and over-end strike changes
- Individual batting scorecards (runs, balls, fours, sixes, strike rate) and bowling figures (overs, runs, wickets, economy)
- First innings, target chase, live score, wickets, overs, run rate, and match result
- Light interface colours and static cricket equipment/pitch illustration; no character art or animations

## Next development priorities

More complete cricket extras/rules (wides and no-balls), bowler over-limit enforcement, tournament progression, saved match history, and final gameplay testing on Windows.

All source files should include explanatory comments.
