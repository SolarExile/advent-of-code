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

if (ids.Length == 0)
{
    Console.WriteLine($"No IDs found.");
    return 0;
}
// TODO: Solve Part 1 using ids.

var dictionary = new Dictionary<string, int>();

foreach (var VARIABLE in ids)
{
    if (!dictionary.TryGetValue(VARIABLE.ToString(), out var value))
    {
        dictionary.Add(VARIABLE.ToString(), 1);
    }
    else
    {
        dictionary[VARIABLE.ToString()] = value + 1;
    }
}

List<string> top3 = dictionary.OrderByDescending(pair => pair.Value).Take(3).Select(pair => pair.Key).ToList();

int multiplicationTop3 = top3.Select(id => int.Parse(id)).Aggregate((a, b) => a * b);

Console.WriteLine($"{multiplicationTop3}");
// TODO: Add Part 2 after you unlock it on Advent of Code.

List<string> bottom3 = dictionary.OrderBy(pair => pair.Value).Take(3).Select(pair => pair.Key).ToList();

int multiplicationBottom3 = bottom3.Select(id => int.Parse(id)).Aggregate((a, b) => a * b);

Console.WriteLine($"{multiplicationBottom3}");
return 0;
