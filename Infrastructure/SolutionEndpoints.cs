using System.Diagnostics;
using System.Reflection;

namespace AdventOfCode.Infrastructure;

public static class SolutionEndpoints
{
    /// <summary>Registers every non-abstract <see cref="ISolution"/> in this assembly.</summary>
    public static IServiceCollection AddSolutions(this IServiceCollection services)
    {
        var types = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ISolution).IsAssignableFrom(t));

        foreach (var type in types)
            services.AddSingleton(typeof(ISolution), type);

        return services;
    }

    /// <summary>Maps GET /day{NN}/part1 and /day{NN}/part2 for each discovered solution.</summary>
    public static void MapSolutionEndpoints(this WebApplication app)
    {
        var inputDir = Path.Combine(app.Environment.ContentRootPath, "Inputs");

        foreach (var solution in app.Services.GetServices<ISolution>().OrderBy(s => s.Day))
        {
            var day = solution.Day;
            var group = app.MapGroup($"/day{day:D2}").WithTags($"Day {day:D2}");

            group.MapGet("/part1", (bool example = false) => Run(solution, 1, example, inputDir))
                .WithSummary($"Day {day} - Part 1");
            group.MapGet("/part2", (bool example = false) => Run(solution, 2, example, inputDir))
                .WithSummary($"Day {day} - Part 2");
        }
    }

    private static IResult Run(ISolution solution, int part, bool example, string inputDir)
    {
        var fileName = example ? $"day{solution.Day:D2}.example.txt" : $"day{solution.Day:D2}.txt";
        var path = Path.Combine(inputDir, fileName);

        if (!File.Exists(path))
            return Results.NotFound($"Input file not found: Inputs/{fileName}");

        // Normalize line endings and drop the trailing newline AoC inputs come with.
        var input = File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n');

        var sw = Stopwatch.StartNew();
        var answer = part == 1 ? solution.Part1(input) : solution.Part2(input);
        sw.Stop();

        return Results.Ok(new
        {
            day = solution.Day,
            part,
            example,
            answer = answer?.ToString(),
            elapsedMs = sw.Elapsed.TotalMilliseconds,
        });
    }
}
