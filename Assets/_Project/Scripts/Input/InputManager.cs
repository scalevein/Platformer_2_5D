using UnityEngine;

public class InputManager : MonoBehaviour
{
    private GameControls controls;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool AttackPressed { get; private set; }

    private void Awake()
    {
        controls = new GameControls();

        controls.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        controls.Player.Jump.performed += _ => JumpPressed = true;
        controls.Player.Attack.performed += _ => AttackPressed = true;
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    // Сделали Enable публичным — GameManager будет вызывать его при смене сцены
    public void Enable()
    {
        controls.Enable();
    }

    public void ConsumeJump()
    {
        JumpPressed = false;
    }

    public void ConsumeAttack()
    {
        AttackPressed = false;
    }
}