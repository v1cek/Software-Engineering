namespace Patterns;

internal static class PatternsPractice
{
    public static void Run()
    {
        Console.WriteLine("Independent exercises:");
        AudioSettings.Instance.Volume = 65;
        Console.WriteLine($"Music volume: {AudioSettings.Instance.Volume}%");

        var achievements = new AchievementSystem();
        achievements.Unlocked += name => Console.WriteLine($"HUD achievement: {name}");
        achievements.Unlocked += name => Console.WriteLine($"Log achievement: {name}");
        achievements.Unlock("First pickup");
        achievements.Unlock("First pickup");
    }
}

internal sealed class AudioSettings
{
    private AudioSettings() { }

    public static AudioSettings Instance { get; } = new();
    public int Volume { get; set; } = 100;
}

internal sealed class AchievementSystem
{
    private readonly HashSet<string> unlocked = new();
    public event Action<string>? Unlocked;

    public void Unlock(string achievement)
    {
        if (unlocked.Add(achievement))
            Unlocked?.Invoke(achievement);
    }
}
