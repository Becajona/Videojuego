using UnityEngine;

public class UIFadeIn : MonoBehaviour
{
    public CanvasGroup cg;
    public float duration = 0.6f;
    float t;

    void Start()
    {
        if (!cg) cg = GetComponent<CanvasGroup>();
        cg.alpha = 0f;
    }

    void Update()
    {
        if (t < duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.SmoothStep(0f, 1f, t / duration);
        }
    }
}
