foreach (int score in new[] { 15, 10, 7 })
{
    if (score > 10)
        Console.WriteLine($"Score {score}: above 10");
    else
        Console.WriteLine($"Score {score}: 10 or below");
}

int level = 2;
switch (level)
{
    case 1: Console.WriteLine("Easy"); break;
    case 2: Console.WriteLine("Medium"); break;
    case 3: Console.WriteLine("Hard"); break;
    default: Console.WriteLine("Invalid level"); break;
}

Console.Write("for: ");
for (int number = 1; number <= 5; number++)
    Console.Write($"{number} ");
Console.WriteLine();

Console.Write("while: ");
int remaining = 5;
while (remaining > 0)
{
    Console.Write($"{remaining} ");
    remaining--;
}
Console.WriteLine();

int evenSum = 0;
for (int number = 1; number <= 50; number++)
{
    if (number % 2 == 0)
        evenSum += number;
}
Console.WriteLine($"Sum of even numbers from 1 to 50: {evenSum}");

// Repeat until the user enters zero or closes input.
int value = -1;
do
{
    Console.Write("Enter a whole number (0 to exit): ");
    string? input = Console.ReadLine();
    if (input is null)
        break;
    if (!int.TryParse(input, out value))
    {
        Console.WriteLine("Please enter a whole number.");
        value = -1;
        continue;
    }
    Console.WriteLine(value == 0 ? "Done" : $"Entered: {value}");
} while (value != 0);

if (args.Length == 1 && args[0] == "--practice")
{
    Console.Write("Enter a positive whole number N: ");
    if (!int.TryParse(Console.ReadLine(), out int limit) || limit < 1)
    {
        Console.WriteLine("N must be a positive whole number.");
        return;
    }

    Console.WriteLine($"{limit} is {(limit % 2 == 0 ? "even" : "odd")}.");
    long total = 0;
    for (long number = 1; number <= limit; number++)
        total += number;

    Console.WriteLine($"Sum from 1 to {limit}: {total}");
    Console.Write("Enter a month number: ");
    if (int.TryParse(Console.ReadLine(), out int month))
    {
        switch (month)
        {
            case 12: case 1: case 2: Console.WriteLine("Winter"); break;
            case 3: case 4: case 5: Console.WriteLine("Spring"); break;
            case 6: case 7: case 8: Console.WriteLine("Summer"); break;
            case 9: case 10: case 11: Console.WriteLine("Autumn"); break;
            default: Console.WriteLine("Invalid month"); break;
        }
    }
    else
    {
        Console.WriteLine("Invalid month");
    }

    for (int multiplier = 1; multiplier <= 10; multiplier++)
        Console.WriteLine($"5 x {multiplier} = {5 * multiplier}");
}
