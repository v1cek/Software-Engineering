internal static class VehiclesPractice
{
    public static void Run()
    {
        Console.WriteLine("Independent exercises:");
        Vehicle[] vehicles = { new Car("Skoda", 110), new Bicycle("Trek", 9) };
        foreach (Vehicle vehicle in vehicles)
            vehicle.Move();
    }
}

internal abstract class Vehicle(string name)
{
    public virtual void Move() => Console.Write($"{name}: ");
}

internal sealed class Car(string name, int enginePower) : Vehicle(name)
{
    public int EnginePower { get; } = enginePower;

    public override void Move()
    {
        base.Move();
        Console.WriteLine($"engine running ({EnginePower} hp)");
    }
}

internal sealed class Bicycle(string name, int numberOfGears) : Vehicle(name)
{
    public int NumberOfGears { get; } = numberOfGears;

    public override void Move()
    {
        base.Move();
        Console.WriteLine($"pedaling ({NumberOfGears} gears)");
    }
}
