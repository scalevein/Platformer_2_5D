using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 3, -8);
    [SerializeField] private float smoothSpeed = 5f;

    private void Start()
    {
        // Если цель не назначена вручную — ищем Player по тегу
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
            else
                Debug.LogError("CameraFollow: Не найден объект с тегом Player!");
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Желаемая позиция камеры = позиция игрока + смещение
        Vector3 desiredPosition = target.position + offset;

        // Плавное перемещение
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}