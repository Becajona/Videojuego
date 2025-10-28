using UnityEngine;

public class UIBackgroundSway : MonoBehaviour
{
    public float amplitude = 20f;  // píxeles de vaivén
    public float speed = 0.2f;     // velocidad del vaivén

    RectTransform rt;
    Vector2 startPos;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        startPos = rt.anchoredPosition;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.unscaledTime * speed) * amplitude;
        rt.anchoredPosition = startPos + new Vector2(x, 0f);
    }
}
