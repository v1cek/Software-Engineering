var warrior = new Warrior("Bohdan", 100, 22);
var mage = new Mage("Yana", 65, 70);
warrior.Attack();
mage.CastSpell();

Console.WriteLine("Actions through Character references:");
Character[] party = { warrior, mage, new Healer("Oksana", 82, 25) };
foreach (Character member in party)
{
    member.ShowInfo();
    member.Action();
}

VehiclesPractice.Run();

class Character(string name, int health)
{
    protected string Name { get; } = name;

    public virtual void ShowInfo() => Console.WriteLine($"{Name}: {health} HP");
    public virtual void Action() => Console.WriteLine($"{Name} waits.");
}

sealed class Warrior(string name, int health, int strength) : Character(name, health)
{
    public void Attack() => Console.WriteLine($"{Name} attacks with strength {strength}.");
    public override void Action() => Attack();

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Strength: {strength}");
    }
}

sealed class Mage(string name, int health, int mana) : Character(name, health)
{
    public void CastSpell() => Console.WriteLine($"{Name} casts a spell.");
    public override void Action() => CastSpell();

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Mana: {mana}");
    }
}

sealed class Healer(string name, int health, int healingPower) : Character(name, health)
{
    public void Heal() => Console.WriteLine($"{Name} heals an ally for {healingPower} HP.");
    public override void Action() => Heal();
}
