using UnityEngine;

public sealed class DataTypes : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private string enemyName = "Orc";
    [SerializeField] private bool hasShield = true;
    [SerializeField] private int baseDamage = 20;
    [SerializeField] private int bonusDamage = 5;

    private void Start()
    {
        var enemy = new EnemyStats(enemyName, baseDamage, health, speed);
        int damage = enemy.AttackWithBonus(bonusDamage);
        Debug.Log($"Health: {enemy.Health}, speed: {enemy.Speed}, enemy: {enemy.Name}, shield: {hasShield}");
        Debug.Log($"Sum: {damage}; difference: {baseDamage - bonusDamage}; product: {baseDamage * bonusDamage}");
        Debug.Log($"Is alive: {health > 0}");
        Debug.Log("Enemy " + enemy.Name + " deals " + damage + " damage");
    }
}
