# PublicTransport

A Windows Forms public transport simulation for modeling lines, vehicles, stations, and passenger flow.

## Build

From `student-simekj10\PublicTransport\PublicTransport`:

```powershell
dotnet build PublicTransport.csproj
```

## Run

Open `PublicTransport.csproj` in Visual Studio, or run the executable from `bin\Debug\net6.0-windows`.

## Files

- `Program.cs` — app entry point
- `Form1.cs` — main UI and controls
- `core.cs` — simulation model and event handling
- `fileLoader.cs` — input loading
- `tests.cs` — built-in test mode
- `ProgramDocumentation.txt`, `UserDocumentation.txt` — project docs
- `testData/` — example input sets

## Notes

- Uses .NET 6 Windows Forms
- `tests.cs` is enabled via a debug flag in `Form1.cs`
