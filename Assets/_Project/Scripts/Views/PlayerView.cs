using UnityEngine;

/// <summary>
/// Отвечает только за визуальное отображение.
/// </summary>
public class PlayerView : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void PlayMoveAnimation(bool isMoving)
    {
        if (animator != null)
            animator.SetBool("isMoving", isMoving);
    }

    public void PlayJumpTrigger()
    {
        if (animator != null)
            animator.SetTrigger("Jump");
    }

    public void PlayAttackTrigger()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
    }
}