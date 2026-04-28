using UnityEngine;

/// <summary>
/// Контроллер атаки игрока.
/// </summary>
public class PlayerAttackController : MonoBehaviour
{
    [SerializeField] private Collider attackCollider; // Ссылка на коллайдер AttackZone
    [SerializeField] private int damage = 20;          // Урон атаки
    [SerializeField] private float attackDuration = 0.2f; // Длительность одного удара

    private InputManager input;

    private void Awake()
    {
        input = FindFirstObjectByType<InputManager>();

        // На старте выключаем коллайдер атаки
        if (attackCollider != null)
            attackCollider.enabled = false;
    }

    private void Update()
    {
        // Если нажата кнопка атаки — выполняем удар
        if (input.AttackPressed)
        {
            PerformAttack();
            input.ConsumeAttack(); // Сбрасываем флаг
        }
    }

    private void PerformAttack()
    {
        if (attackCollider == null) return;

        Debug.Log("Атака!");

        // Включаем коллайдер
        attackCollider.enabled = true;

        // Выключаем через attackDuration секунд
        Invoke(nameof(DisableAttackCollider), attackDuration);
    }

    private void DisableAttackCollider()
    {
        attackCollider.enabled = false;
    }

    // Когда в зону атаки входит враг
    private void OnTriggerEnter(Collider other)
    {
        // Пытаемся найти компонент здоровья врага
        if (other.TryGetComponent<EnemyHealthController>(out var enemy))
        {
            enemy.TakeDamage(damage);
            Debug.Log($"Попал по врагу! Урон: {damage}");
        }
    }
}