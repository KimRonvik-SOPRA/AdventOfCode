namespace AdventOfCode.Infrastructure;

/// <summary>
/// Implement this once per day. Classes are discovered automatically at startup
/// and get their own endpoints in Swagger.
/// </summary>
public interface ISolution
{
    /// <summary>Day number, 1-25.</summary>
    int Day { get; }

    object? Part1(string input);

    object? Part2(string input);
}
