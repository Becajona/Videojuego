using UnityEngine;

public class PlayerSpawnHandler : MonoBehaviour
{
    [Tooltip("Tag del jugador en la escena")]
    public string playerTag = "Player";

    private void Awake()
    {
        // Leemos el spawn guardado (si no hay, no hacemos nada)
        string id = PlayerPrefs.GetString("SpawnPoint", string.Empty);
        if (string.IsNullOrEmpty(id)) return;

        // Buscamos al jugador
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player == null) return;

        // Buscamos un SpawnPoint cuyo id coincida
        SpawnPoint[] points = FindObjectsOfType<SpawnPoint>();
        foreach (var p in points)
        {
            if (p.id == id)
            {
                player.transform.position = p.transform.position;
                break;
            }
        }

        // Limpiamos para la siguiente transición
        PlayerPrefs.DeleteKey("SpawnPoint");
    }
}
