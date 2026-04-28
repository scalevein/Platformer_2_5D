using UnityEngine;

/// <summary>
/// Логика собираемого предмета (монета, здоровье и т.д.)
/// </summary>
public class CollectableController : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;     // Сколько монет даёт
    [SerializeField] private AudioClip collectSound; // Звук сбора (пока без звука, но поле готово)
    [SerializeField] private GameObject collectEffect; // Эффект сбора (частицы)

    // OnTriggerEnter срабатывает, когда что-то входит в зону с IsTrigger
    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, игрок ли это
        if (other.TryGetComponent<PlayerController>(out var player))
        {
            // Добавляем монеты игроку
            player.AddCoins(coinValue);

            // Визуальный эффект (если есть)
            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }

            // Звук (если есть)
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            // Уничтожаем монету
            Destroy(gameObject);
        }
    }
}