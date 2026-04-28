using UnityEngine;

/// <summary>
/// Наносит урон игроку при столкновении.
/// </summary>
public class EnemyDamageController : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float knockbackForce = 5f; // Сила отбрасывания

    // OnCollisionEnter — когда враг физически сталкивается с чем-то
    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, игрок ли это
        if (collision.gameObject.TryGetComponent<PlayerController>(out var player))
        {
            // Наносим урон
            player.TakeDamage(damage);

            // Отбрасываем игрока назад
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                // Направление отбрасывания: от врага
                Vector3 direction = (collision.transform.position - transform.position).normalized;
                direction.z = 0; // Ограничиваем 2.5D

                playerRb.AddForce(direction * knockbackForce, ForceMode.Impulse);
            }
        }
    }
}