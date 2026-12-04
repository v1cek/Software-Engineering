Hello();
GreetUser("Olena");
GreetUser("Maksym");
int product = Multiply(6, 7);
Console.WriteLine($"6 × 7 = {product}");

int points = 12;
AddBonus(ref points, 5);
Console.WriteLine($"Points after ref: {points}");
Square(9, out int squared);
Console.WriteLine($"Square via out: {squared}");
int[] numbers = { 2, 5, 8, 11, 4 };
Console.WriteLine($"Sum of even elements: {SumEven(numbers)}");
Console.WriteLine($"Min: {Minimum(4, 9, 8)}; max: {Maximum(4, 9, 8)}; average: {Average(4, 9, 8):F2}");
Console.WriteLine($"17 is prime: {IsPrime(17)}; 21 is prime: {IsPrime(21)}");
Console.WriteLine($"Largest element: {Largest(numbers)}");
Console.WriteLine($"Vowels in \"Привіт, Україно!\": {CountVowels("Привіт, Україно!")}");
PrintTimesTable(7);

// A void method performs an action without returning a value.
static void Hello() => Console.WriteLine("Hello, World!");
static void GreetUser(string name) => Console.WriteLine($"Hello, {name}!");
static int Multiply(int a, int b) => a * b;

// ref changes an existing variable; out supplies a value to the caller.
static void AddBonus(ref int points, int bonus) => points += bonus;
static void Square(int value, out int result) => result = value * value;

static int SumEven(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        if (number % 2 == 0)
            sum += number;
    }
    return sum;
}

static int Minimum(int a, int b, int c) => Math.Min(a, Math.Min(b, c));
static int Maximum(int a, int b, int c) => Math.Max(a, Math.Max(b, c));
static double Average(int a, int b, int c) => (a + (double)b + c) / 3;

static bool IsPrime(int number)
{
    if (number < 2)
        return false;

    // A composite number has a factor at or below its square root.
    for (int divisor = 2; divisor <= number / divisor; divisor++)
    {
        if (number % divisor == 0)
            return false;
    }
    return true;
}

static int Largest(int[] values) => values.Max();

static int CountVowels(string text)
{
    const string vowels = "аеєиіїоуюяaeiou";
    return text.Count(letter => vowels.Contains(char.ToLowerInvariant(letter)));
}

static void PrintTimesTable(int number)
{
    for (int i = 1; i <= 10; i++)
        Console.WriteLine($"{number} × {i} = {Multiply(number, i)}");
}

