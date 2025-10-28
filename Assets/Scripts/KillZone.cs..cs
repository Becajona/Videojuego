using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Respawn rápido: reubica al jugador al inicio
            other.transform.position = new Vector3(-1.5f, -0.5f, 0f);
            // Si tienes vida, aquí podrías restarla.
        }
    }
}
