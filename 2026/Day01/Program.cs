if (args.Length != 1)
{
    Console.Error.WriteLine("Pass the path to your puzzle input.");
    return 1;
}

var input = File.ReadAllText(args[0]).TrimEnd('\r', '\n');

// TODO: Solve Part 1 and Part 2 using input.
Console.WriteLine($"Loaded {input.Length} characters.");
return 0;
