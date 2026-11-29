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

- Team selection and toss
- Difficulty selection
- Timed arithmetic questions
- Shot selection after a correct answer
- Live innings score, wickets, overs, and run rate

## Planned work

Playing XI management, second innings and chase logic, match formats, tournament progression, save/load, audio, improved visuals, and final Windows packaging.

All source files should include explanatory comments as the project grows.
