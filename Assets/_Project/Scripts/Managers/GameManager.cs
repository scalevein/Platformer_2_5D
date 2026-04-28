using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Глобальный менеджер игры (Singleton).
/// Не уничтожается при смене сцен.
/// </summary>
public class GameManager : MonoBehaviour
{
    // Singleton — единственный экземпляр
    public static GameManager Instance { get; private set; }

    // Данные, которые сохраняются между сценами
    public int totalCoins;
    public int playerHealth = 100;
    public int currentLevel = 1;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Не уничтожать при смене сцены
            Debug.Log("GameManager создан и сохранён");
        }
        else
        {
            Destroy(gameObject); // Уничтожить дубликат
            Debug.Log("Уничтожен дубликат GameManager");
        }
    }

    private void Start()
    {
        // Подписываемся на событие загрузки сцены
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Загружена сцена: {scene.name}");

        // Здесь можно включить InputManager для новой сцены
        InputManager input = FindFirstObjectByType<InputManager>();
        if (input != null)
        {
            input.Enable();
        }
    }

    // Метод для перехода на следующий уровень
    public void LoadNextLevel()
    {
        currentLevel++;
        SceneManager.LoadScene($"Scene_Level{currentLevel}");
    }

    // Перезапуск текущего уровня
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        // Отписываемся от события, чтобы избежать ошибок
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}