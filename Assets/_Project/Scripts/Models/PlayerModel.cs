using System;

/// <summary>
/// Модель данных игрока. Не зависит от Unity, только логика и данные.
/// </summary>
public class PlayerModel
{
    public int MaxHealth { get; private set; } = 100;
    public int CurrentHealth { get; private set; }
    public int CoinsCollected { get; private set; }

    // События — уведомляют View об изменениях
    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnCoinsChanged;

    public PlayerModel()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        CurrentHealth = Math.Max(CurrentHealth, 0); // здоровье не может быть меньше 0
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void AddCoins(int amount)
    {
        CoinsCollected += amount;
        OnCoinsChanged?.Invoke(CoinsCollected);
    }
}