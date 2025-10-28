using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChase : MonoBehaviour
{
    public float speed = 2.2f;
    public int health = 2;
    public float timeOnDeath = 2f;     // +tiempo al morir
    public float timeOnHitPlayer = -1f; // -tiempo si toca al jugador

    Rigidbody2D rb;
    Transform player;
    GameTimer timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
        timer = FindObjectOfType<GameTimer>();
    }

    void FixedUpdate()
    {
        if (!player) return;
        Vector2 dir = (player.position - transform.position).normalized;
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }

    public void TakeHit(int dmg)
    {
        health -= dmg;
        if (health <= 0)
        {
            if (timer) timer.AddTime(timeOnDeath);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // golpe del jugador
        if (other.CompareTag("PlayerHit"))
        {
            TakeHit(1);
        }
        // contacto con jugador: quita tiempo
        if (other.CompareTag("Player"))
        {
            if (timer && timeOnHitPlayer != 0f)
                timer.AddTime(timeOnHitPlayer);
        }
    }
}
