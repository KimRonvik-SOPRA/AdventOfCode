# Advent of Code (C#)

ASP.NET Core API where each day's solution is exposed as a Swagger endpoint.

## Running

```
dotnet run
```

Then open http://localhost:5099/swagger.

## Adding a day

1. Copy `Solutions/Day01.cs` to `Solutions/DayNN.cs`, rename the class and set `Day`.
2. Put your input in `Inputs/dayNN.txt` (and optionally the example in `Inputs/dayNN.example.txt`).
3. Restart the app: `GET /dayNN/part1` and `/dayNN/part2` appear in Swagger automatically.
   Use `?example=true` to run against the example input.

Inputs are git-ignored, as Advent of Code asks that they not be shared.
