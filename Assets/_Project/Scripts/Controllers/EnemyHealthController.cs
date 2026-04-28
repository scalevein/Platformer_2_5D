using UnityEngine;

/// <summary>
/// Здоровье врага. Получает урон и умирает.
/// </summary>
public class EnemyHealthController : MonoBehaviour
{
    [SerializeField] private int health = 50;

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log($"Враг получил {damage} урона. Осталось: {health}");

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Враг умер!");
        Destroy(gameObject);
    }
}