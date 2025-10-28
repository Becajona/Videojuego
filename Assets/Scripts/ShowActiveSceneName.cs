using UnityEngine;
using UnityEngine.SceneManagement;

public class ShowActiveSceneName : MonoBehaviour
{
    void Start()
    {
        Debug.Log(">>> Active Scene: " + SceneManager.GetActiveScene().name);
    }
}
