using UnityEngine;

/// <summary>
/// Просто вращает объект для красоты.
/// </summary>
public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 90, 0);

    private void Update()
    {
        // Вращаем объект с заданной скоростью
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}