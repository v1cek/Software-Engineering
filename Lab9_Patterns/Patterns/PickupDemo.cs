namespace Patterns;

sealed class GameManager
{
    public static GameManager Instance { get; } = new GameManager();
    public int Score { get; private set; }

    private GameManager() { }

    public void AddScore(int points) => Score += points;
}

interface ISubscriber
{
    void UpdateUI(string item);
}

sealed class EventManager
{
    private readonly List<ISubscriber> subscribers = new();

    public void Subscribe(ISubscriber subscriber)
    {
        if (!subscribers.Contains(subscriber))
            subscribers.Add(subscriber);
    }

    public void Unsubscribe(ISubscriber subscriber) => subscribers.Remove(subscriber);

    public void Publish(string item)
    {
        foreach (ISubscriber subscriber in subscribers.ToArray())
            subscriber.UpdateUI(item);
    }
}

sealed class InventoryHud : ISubscriber
{
    public void UpdateUI(string item) => Console.WriteLine($"HUD: picked up {item}");
}

sealed class PickupLog : ISubscriber
{
    public void UpdateUI(string item) => Console.WriteLine($"Log: {item}");
}

sealed class CoinPickup(EventManager events)
{
    public void Collect()
    {
        GameManager.Instance.AddScore(10);
        events.Publish("Coin");
    }
}

sealed class RoundBonus
{
    public void Apply() => GameManager.Instance.AddScore(5);
}

sealed class DirectPickup(InventoryHud hud, PickupLog log)
{
    public void Collect()
    {
        hud.UpdateUI("Key");
        log.UpdateUI("Key");
    }
}

