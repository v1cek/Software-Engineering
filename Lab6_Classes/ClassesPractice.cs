internal static class ClassesPractice
{
    public static void Run()
    {
        Console.WriteLine("Independent exercises:");
        var car = new Car("Skoda", 2018, 82_400);
        car.Drive(65);
        Console.WriteLine($"{car.Brand} ({car.Year}): {car.Mileage} km");

        Book[] books =
        {
            new("Місто", "Валер’ян Підмогильний", 1928),
            new("Тигролови", "Іван Багряний", 1944)
        };
        foreach (Book book in books)
            book.DisplayInfo();
    }
}

internal sealed class Car(string brand, int year, int mileage)
{
    public string Brand { get; } = brand;
    public int Year { get; } = year;
    public int Mileage { get; private set; } = mileage;

    public void Drive(int distance)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(distance);
        Mileage = checked(Mileage + distance);
    }
}

internal sealed class Book(string title, string author, int year)
{
    public string Title { get; } = title;
    public string Author { get; } = author;
    public int Year { get; } = year;

    public void DisplayInfo() => Console.WriteLine($"{Title} — {Author}, {Year}");
}
