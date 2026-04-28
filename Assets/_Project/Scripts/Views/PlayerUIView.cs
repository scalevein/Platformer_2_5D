using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Управляет отображением UI игрока.
/// </summary>
public class PlayerUIView : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private Slider healthSlider;

    private void Awake()
    {
        // Если поля не назначены в инспекторе, попробуем найти автоматически
        if (coinsText == null)
            coinsText = GetComponentInChildren<TMP_Text>();
    }

    public void UpdateCoins(int coins)
    {
        if (coinsText != null)
            coinsText.text = $"Coins: {coins}";
    }

    public void UpdateHealth(int current, int max)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }
    }
}