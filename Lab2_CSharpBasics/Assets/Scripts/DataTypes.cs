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
        int damage = baseDamage + bonusDamage;
        Debug.Log($"Health: {health}, speed: {speed}, enemy: {enemyName}, shield: {hasShield}");
        Debug.Log($"Sum: {damage}; difference: {baseDamage - bonusDamage}; product: {baseDamage * bonusDamage}");
        Debug.Log($"Is alive: {health > 0}");
        Debug.Log("Enemy " + enemyName + " deals " + damage + " damage");
    }
}

