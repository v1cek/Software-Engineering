var targets = new List<IDamageable> { new Player(), new Enemy(), new Boss() };
foreach (IDamageable target in targets)
    target.TakeDamage(15);

Weapon[] weapons = { new Sword(), new Bow() };
foreach (Weapon weapon in weapons)
{
    weapon.ShowInfo();
    weapon.Attack();
}

var character = new Character();
IMovable mover = character;
IAttackable attacker = character;
mover.Move();
attacker.Attack();

InterfacesPractice.Run();

interface IDamageable
{
    void TakeDamage(int amount);
}

sealed class Enemy : IDamageable
{
    public void TakeDamage(int amount) => Console.WriteLine($"Enemy took {amount} damage!");
}

sealed class Player : IDamageable
{
    private int health = 100;

    public void TakeDamage(int amount)
    {
        health = Math.Max(0, health - amount);
        Console.WriteLine($"Player lost {amount} HP. Remaining: {health}.");
    }
}

sealed class Boss : IDamageable
{
    public void TakeDamage(int amount) => Console.WriteLine($"Boss took {amount} damage. Boss enraged!");
}

abstract class Weapon(string name)
{
    public void ShowInfo() => Console.WriteLine($"Weapon: {name}");
    public abstract void Attack();
}

sealed class Sword() : Weapon("Sword")
{
    public override void Attack() => Console.WriteLine("Swing sword!");
}

sealed class Bow() : Weapon("Bow")
{
    public override void Attack() => Console.WriteLine("Shoot arrow!");
}

interface IMovable
{
    void Move();
}

interface IAttackable
{
    void Attack();
}

sealed class Character : IMovable, IAttackable
{
    public void Move() => Console.WriteLine("Character steps forward.");
    public void Attack() => Console.WriteLine("Character attacks.");
}
