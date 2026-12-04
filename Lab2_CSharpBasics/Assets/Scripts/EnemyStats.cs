internal sealed class EnemyStats
{
    public EnemyStats(string name, int attack, int health, float speed)
    {
        Name = name;
        Attack = attack;
        Health = health;
        Speed = speed;
    }

    public string Name { get; }
    public int Attack { get; }
    public int Health { get; }
    public float Speed { get; }

    public int AttackWithBonus(int bonus) => Attack + bonus;
}
