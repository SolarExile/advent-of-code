if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --project 2026/Day01 -- <path-to-input>");
    return 1;
}

// The puzzle input contains one numeric ID per line.
var ids = File.ReadLines(args[0])
    .Where(line => !string.IsNullOrWhiteSpace(line))
    .Select(long.Parse)
    .ToArray();

Console.WriteLine($"Loaded {ids.Length} IDs.");

// TODO: Solve Part 1 using ids.
// TODO: Add Part 2 after you unlock it on Advent of Code.
return 0;
