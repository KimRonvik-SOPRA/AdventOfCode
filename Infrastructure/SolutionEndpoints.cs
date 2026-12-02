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

    /// <summary>
    /// Maps POST /day{NN}/part1 and /day{NN}/part2 for each discovered solution.
    /// The puzzle input is sent as the request body (text/plain).
    /// </summary>
    public static void MapSolutionEndpoints(this WebApplication app)
    {
        foreach (var solution in app.Services.GetServices<ISolution>().OrderBy(s => s.Day))
        {
            var day = solution.Day;
            var group = app.MapGroup($"/day{day:D2}").WithTags($"Day {day:D2}");

            group.MapPost("/part1", (HttpRequest request) => Run(solution, 1, request))
                .Accepts<string>("text/plain")
                .WithSummary($"Day {day} - Part 1");
            group.MapPost("/part2", (HttpRequest request) => Run(solution, 2, request))
                .Accepts<string>("text/plain")
                .WithSummary($"Day {day} - Part 2");
        }
    }

    private static async Task<IResult> Run(ISolution solution, int part, HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync();

        // Normalize line endings and drop the trailing newline AoC inputs come with.
        var input = body.ReplaceLineEndings("\n").TrimEnd('\n');

        if (input.Length == 0)
            return Results.BadRequest("Request body is empty: paste the puzzle input as text/plain.");

        var sw = Stopwatch.StartNew();
        var answer = part == 1 ? solution.Part1(input) : solution.Part2(input);
        sw.Stop();

        return Results.Ok(new
        {
            day = solution.Day,
            part,
            answer = answer?.ToString(),
            elapsedMs = sw.Elapsed.TotalMilliseconds,
        });
    }
}
