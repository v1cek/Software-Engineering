internal static class InterfacesPractice
{
    public static void Run()
    {
        Console.WriteLine("Independent exercises:");
        var merchant = new NPC("Merchant");
        IInteractable[] entities = { new Door(), new Chest(), merchant };
        foreach (IInteractable entity in entities)
            entity.Interact();

        merchant.Talk();
        Shape[] shapes = { new Circle(2), new Rectangle(3, 5) };
        foreach (Shape shape in shapes)
            Console.WriteLine($"{shape.GetType().Name} area: {shape.GetArea():F2}");
    }
}

internal interface IInteractable
{
    void Interact();
}

internal sealed class Door : IInteractable
{
    public void Interact() => Console.WriteLine("Door opened.");
}

internal sealed class Chest : IInteractable
{
    public void Interact() => Console.WriteLine("Chest unlocked.");
}

internal sealed class NPC(string name) : IInteractable
{
    public void Interact() => Console.WriteLine($"Talk prompt: {name}");
    public void Talk() => Console.WriteLine($"{name}: Welcome to the market.");
}

internal abstract class Shape
{
    public abstract double GetArea();
}

internal sealed class Circle(double radius) : Shape
{
    public override double GetArea() => Math.PI * radius * radius;
}

internal sealed class Rectangle(double width, double height) : Shape
{
    public override double GetArea() => width * height;
}
