using System.Collections.Generic;

int[] numbers = { 8, 14, 3, 21, 9 };
int sum = 0;
int max = numbers[0];
for (int i = 0; i < numbers.Length; i++)
{
    int number = numbers[i];
    Console.WriteLine($"numbers[{i}] = {number}");
    sum += number;
    if (number > max)
        max = number;
}
Console.WriteLine($"Sum: {sum}; average: {(double)sum / numbers.Length:F1}; max: {max}");

foreach (string name in new[] { "Olena", "Maksym", "Ira" })
    Console.WriteLine($"Hello, {name}");

var prices = new List<int>();
prices.Add(8);
prices.Add(12);
prices.Add(20);
prices.Add(35);
Console.WriteLine($"Prices before removal ({prices.Count}): {string.Join(", ", prices)}");
prices.Remove(12);
Console.WriteLine($"Prices after removing 12: {string.Join(", ", prices)}");
if (prices.Contains(20))
    Console.WriteLine("Value found: 20");

var results = new List<int>();
foreach (int price in prices)
{
    if (price > 10)
        results.Add(price);
}
Console.WriteLine($"Prices above 10: {string.Join(", ", results)}");

var random = new Random(42);
var sorted = new List<int>();
for (int i = 0; i < 10; i++)
    sorted.Add(random.Next(1, 100));

Console.WriteLine($"Before sorting: {string.Join(", ", sorted)}");
sorted.Sort();
Console.WriteLine($"After sorting: {string.Join(", ", sorted)}");
Console.WriteLine($"Minimum: {numbers.Min()}; sum of even elements: {numbers.Where(n => n % 2 == 0).Sum()}");
var combined = new List<int>(prices);
combined.AddRange(sorted);
Console.WriteLine($"Combined: {string.Join(", ", combined)}");

if (args.Length == 1 && args[0] == "--grades")
{
    var grades = new List<int>();
    while (grades.Count < 5)
    {
        Console.Write($"Grade {grades.Count + 1}/5 (0–100): ");
        string? input = Console.ReadLine();
        if (input is null)
            return;
        if (int.TryParse(input, out int grade) && grade >= 0 && grade <= 100)
            grades.Add(grade);
        else
            Console.WriteLine("Please enter a grade between 0 and 100.");
    }

    double average = grades.Average();
    string result = average >= 85 ? "Excellent" : average >= 60 ? "Passed" : "Needs improvement";
    Console.WriteLine($"Average: {average:F1}; grade: {result}");
}

