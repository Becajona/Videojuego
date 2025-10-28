using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Puntos de patrulla")]
    public Transform pointA;
    public Transform pointB;

    [Header("Movimiento")]
    public float speed = 2f;
    public float waitTime = 0.5f;

    Vector3 _target;
    float _wait;
    Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>(); // opcional
    }

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("[EnemyPatrol] Asigna pointA y pointB en el Inspector.");
            enabled = false;
            return;
        }
        _target = pointB.position;
    }

    void Update()
    {
        if (_wait > 0f) { _wait -= Time.deltaTime; return; }

        Vector3 next = Vector3.MoveTowards(transform.position, _target, speed * Time.deltaTime);

        // Si tienes Rigidbody2D dinámico o kinematic, muévete con física:
        if (_rb != null && !_rb.isKinematic)
            _rb.MovePosition(next);
        else
            transform.position = next;

        if (Vector3.Distance(transform.position, _target) < 0.05f)
        {
            _target = (_target == pointA.position) ? pointB.position : pointA.position;

            // Voltear sprite según dirección
            Vector3 s = transform.localScale;
            s.x = Mathf.Sign(_target.x - transform.position.x) * Mathf.Abs(s.x);
            transform.localScale = s;

            _wait = waitTime;
        }
    }

    // Dibujo en editor para ayudarte a ver la ruta
    void OnDrawGizmosSelected()
    {
        if (pointA && pointB)
        {
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.8f);
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawSphere(pointA.position, 0.07f);
            Gizmos.DrawSphere(pointB.position, 0.07f);
        }
    }
}
