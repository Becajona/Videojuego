using UnityEngine;

public class SceneBootstrap : MonoBehaviour
{
    void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!player) return;

        var spawnId = PlayerPrefs.GetString("SpawnPoint", "");
        if (string.IsNullOrEmpty(spawnId)) return;

        var spawns = FindObjectsOfType<SpawnPoint>(true);
        foreach (var sp in spawns)
        {
            if (sp.id == spawnId)
            {
                player.transform.position = sp.transform.position;
                break;
            }
        }
        PlayerPrefs.DeleteKey("SpawnPoint"); // solo se usa una vez
    }
}
