using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyPatrolController : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Rigidbody rb;
    private Vector3 target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ |
                         RigidbodyConstraints.FreezePositionZ;
    }

    private void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("EnemyPatrolController: точки не назначены!");
            enabled = false;
            return;
        }

        target = pointB.position;
        target.z = 0;
    }

    private void FixedUpdate()
    {
        if (pointA == null || pointB == null) return;

        Vector3 direction = (target - transform.position).normalized;
        direction.z = 0;

        rb.linearVelocity = new Vector3(direction.x * speed, rb.linearVelocity.y, 0);

        float distanceToTarget = Mathf.Abs(transform.position.x - target.x);

        if (distanceToTarget < 0.3f)
        {
            target = (target.x == pointA.position.x) ? pointB.position : pointA.position;
            target.z = 0;
        }

        Debug.DrawLine(transform.position, target, Color.red);
    }

    private void OnDrawGizmosSelected()
    {
        if (pointA != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(pointA.position, 0.3f);
        }
        if (pointB != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
        }
    }
}