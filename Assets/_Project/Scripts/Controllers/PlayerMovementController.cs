using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody rb;
    private InputManager input;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = FindFirstObjectByType<InputManager>();
    }

    private void FixedUpdate()
    {
        // Горизонтальное движение
        float move = input.MoveInput.x;
        rb.linearVelocity = new Vector3(move * moveSpeed, rb.linearVelocity.y, 0);

        // Прыжок
        if (input.JumpPressed && isGrounded)
        {
            Debug.Log("Прыжок!");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            input.ConsumeJump(); // ← Сбрасываем флаг ПОСЛЕ обработки
        }

        // На всякий случай сбрасываем флаг, если игрок в воздухе
        // (иначе прыжок сработает при следующем касании земли без нажатия пробела)
        if (input.JumpPressed && !isGrounded)
        {
            input.ConsumeJump();
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}