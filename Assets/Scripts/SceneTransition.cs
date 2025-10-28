using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string targetScene;
    public string spawnPointName;
    public GameObject prompt;

    bool playerInRange;

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("[Door] Player IN range");
            if (prompt) prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("[Door] Player OUT of range");
            if (prompt) prompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"[Door] E pressed → loading scene '{targetScene}' (spawn = {spawnPointName})");
            if (!string.IsNullOrEmpty(spawnPointName))
                PlayerPrefs.SetString("SpawnPoint", spawnPointName);

            SceneManager.LoadSceneAsync(targetScene, LoadSceneMode.Single);
        }
    }
}
