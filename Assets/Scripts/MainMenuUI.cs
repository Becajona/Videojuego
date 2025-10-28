using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] GameObject howToPanel;

    void Awake()
    {
        // Arranca siempre sin el overlay y con el tiempo “corriendo”
        if (howToPanel) howToPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Play()            => SceneManager.LoadScene("Game");
    public void ShowHowTo()       { if (howToPanel) howToPanel.SetActive(true);  Time.timeScale = 0f; }
    public void HideHowTo()       { if (howToPanel) howToPanel.SetActive(false); Time.timeScale = 1f; }
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
