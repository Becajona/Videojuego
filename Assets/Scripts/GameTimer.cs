using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer I;

    [Header("Timer")]
    public float startTime = 30f;       // tiempo inicial en segundos
    public bool autoStart = true;       // arranca solo al cargar la escena

    [Header("UI")]
    public TextMeshProUGUI timeText;    // arrastra aquí el TimeText

    float t;
    bool running;

    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (I == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Si entras directo a la escena de juego, también arranca
        if (autoStart) ResetTimer();
        UpdateUI();
    }

    void Update()
    {
        if (!running) return;
        t -= Time.deltaTime;
        if (t < 0f) t = 0f;
        UpdateUI();

        if (t <= 0f)
        {
            running = false;
            // Carga la escena de GameOver (ajusta el nombre si es distinto)
            SceneManager.LoadScene("GameOver");
        }
    }

    public void ResetTimer()
    {
        t = startTime;
        running = true;
        UpdateUI();
    }

    public void AddTime(float seconds)
    {
        t += seconds;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (!timeText) return;
        timeText.text = $"⏳ {Mathf.CeilToInt(t)} s";
    }

    void OnSceneLoaded(Scene s, LoadSceneMode mode)
    {
        // Reengancha el TimeText si cambiaste de escena
        if (!timeText)
        {
            var tt = GameObject.Find("TimeText");
            if (tt) timeText = tt.GetComponent<TextMeshProUGUI>();
        }
        if (autoStart && s.name == "Game") ResetTimer();
    }
}
