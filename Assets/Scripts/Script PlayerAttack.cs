using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class PlayerAttack : MonoBehaviour
{
    public Transform hitbox;          // arrastra aquí el hijo Hitbox
    public float attackDuration = 0.12f;
    public float attackCooldown = 0.25f;
    public Vector2 offset = new Vector2(0.6f, 0f); // delante del jugador

    Animator anim;
    float lastAttackTime = -999f;

    // Estos nombres deben coincidir con tus parámetros del Animator
    const string PX = "PosX";
    const string PY = "PosY";
    const string SPEED = "Speed";

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (hitbox) hitbox.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            StartCoroutine(DoAttack());
        }
    }

    IEnumerator DoAttack()
    {
        // Orientar hitbox según la última entrada de movimiento
        float dx = anim ? anim.GetFloat(PX) : 1f;
        float dy = anim ? anim.GetFloat(PY) : 0f;

        Vector2 dir = new Vector2(dx, dy);
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.right; // por si estás quieto

        // Reposiciona el hitbox delante del jugador
        if (hitbox)
        {
            hitbox.localPosition = (Vector3)(dir.normalized * offset.magnitude);
            hitbox.gameObject.SetActive(true);
        }

        // (Opcional) dispara una animación de ataque aquí si la tienes
        // anim.SetTrigger("Attack");

        yield return new WaitForSeconds(attackDuration);

        if (hitbox) hitbox.gameObject.SetActive(false);
    }
}
