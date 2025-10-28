using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuración de aparición")]
    public EnemyChase enemyPrefab;
    public float areaWidth = 18f;
    public float areaHeight = 10f;
    public float spawnEvery = 1.5f;
    public int maxEnemies = 12;

    int alive = 0;

    void OnEnable()
    {
        StartCoroutine(Loop());
    }

    IEnumerator Loop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnEvery);

            if (alive >= maxEnemies || enemyPrefab == null)
                continue;

            Vector2 pos = new Vector2(
                Random.Range(-areaWidth / 2f, areaWidth / 2f),
                Random.Range(-areaHeight / 2f, areaHeight / 2f)
            );

            var e = Instantiate(enemyPrefab, (Vector2)transform.position + pos, Quaternion.identity);
            e.GetComponent<EnemyChase>(); // garantiza que tenga el script
            alive++;

            // Cuando el enemigo muera, resta del conteo
            e.gameObject.AddComponent<OnDestroyNotify>().onDestroyed = () => alive--;
        }
    }

    // 🔹 Dibuja el área visible del spawn en el editor (solo cuando seleccionas el objeto)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0.6f, 0.35f);
        Gizmos.DrawCube(transform.position, new Vector3(areaWidth, areaHeight, 0.1f));

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(areaWidth, areaHeight, 0.1f));
    }
}

// 🔹 Clase auxiliar para reducir el conteo cuando se destruye un enemigo
public class OnDestroyNotify : MonoBehaviour
{
    public System.Action onDestroyed;
    void OnDestroy()
    {
        if (onDestroyed != null)
            onDestroyed();
    }
}
