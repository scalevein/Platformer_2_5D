using UnityEngine;

[CreateAssetMenu(menuName = "Game/GameData")]
public class GameDataSO : ScriptableObject
{
    public int totalCoins;
    public int playerHealth;
    public int currentLevelIndex;

    // Сброс данных (для новой игры)
    public void ResetData()
    {
        totalCoins = 0;
        playerHealth = 100;
        currentLevelIndex = 1;
    }
}