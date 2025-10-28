using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("ID único que debe coincidir con el 'spawnPointName' del portal/puerta.")]
    public string id = "Default";

    // Para verlo en la escena
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.9f);
        Gizmos.DrawWireSphere(transform.position, 0.15f);
        Gizmos.DrawLine(transform.position + Vector3.left * 0.25f, transform.position + Vector3.right * 0.25f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.25f, transform.position + Vector3.down * 0.25f);
    }
}
