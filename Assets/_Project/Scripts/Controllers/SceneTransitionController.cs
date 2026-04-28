using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Переход в другую сцену при входе игрока.
/// </summary>
public class SceneTransitionController : MonoBehaviour
{
    [SerializeField] private string targetSceneName; // Имя сцены для загрузки

    // OnTriggerEnter — когда игрок входит в зону портала
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Переход в сцену: {targetSceneName}");
            SceneManager.LoadScene(targetSceneName);
        }
    }
}