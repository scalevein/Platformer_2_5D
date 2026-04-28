using UnityEngine;

/// <summary>
/// Центральный контроллер игрока.
/// </summary>
public class PlayerController : MonoBehaviour
{
    private PlayerModel model;
    private PlayerView view;
    private PlayerUIView ui;

    private void Awake()
    {
        model = new PlayerModel();
        view = GetComponent<PlayerView>();
        ui = FindFirstObjectByType<PlayerUIView>();

        // Подписываем View на изменения модели
        if (ui != null)
        {
            model.OnCoinsChanged += ui.UpdateCoins;
            model.OnHealthChanged += ui.UpdateHealth;

            // Сразу обновляем UI начальными значениями
            ui.UpdateHealth(model.CurrentHealth, model.MaxHealth);
            ui.UpdateCoins(model.CoinsCollected);
        }
    }

    public void AddCoins(int amount)
    {
        model.AddCoins(amount);
    }

    public void TakeDamage(int damage)
    {
        model.TakeDamage(damage);
    }
}