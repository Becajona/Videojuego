// Assets/Scripts/UIController.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public void Retry() => SceneManager.LoadScene("Game");
    public void GoMenu() => SceneManager.LoadScene("MainMenu");

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // salir del Play en el editor
#else
        Application.Quit(); // salir en build
#endif
    }
}
