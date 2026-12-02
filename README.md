# Advent of Code (C#)

ASP.NET Core API where each day's solution is exposed as a Swagger endpoint.

## Running

```
dotnet run
```

Then open http://localhost:5099/swagger.

## Adding a day

1. Copy `Solutions/Day01.cs` to `Solutions/DayNN.cs`, rename the class and set `Day`.
2. Restart the app: `POST /dayNN/part1` and `/dayNN/part2` appear in Swagger automatically.
3. Paste your puzzle input (or an example) into the request body and execute.
