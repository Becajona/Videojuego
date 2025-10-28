using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;

    Rigidbody2D rb;
    Animator anim;
    Vector2 input;
    float lastX = 0f, lastY = -1f; // mirando al frente por defecto

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Rigidbody settings recomendadas
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
    }

    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        input = Vector2.ClampMagnitude(input, 1f); // misma velocidad en diagonal

        // Mantener última dirección para el Idle
        if (Mathf.Abs(input.x) > 0.01f) lastX = Mathf.Sign(input.x);
        if (Mathf.Abs(input.y) > 0.01f) lastY = Mathf.Sign(input.y);

        anim.SetFloat("MoveX", lastX);
        anim.SetFloat("MoveY", lastY);
        anim.SetFloat("Speed", input.sqrMagnitude);
        anim.SetFloat("PosX", input.x);
        anim.SetFloat("PosY", input.y);
        anim.SetFloat("Speed", input.sqrMagnitude); // opcional, solo si lo usas

    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);
    }
}
