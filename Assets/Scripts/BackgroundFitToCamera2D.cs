using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFitToCamera2D : MonoBehaviour
{
    public Camera targetCamera;
    public bool followCamera = true;

    public enum FitMode { Cover, Contain } // Cover = llena sin bandas; Contain = muestra todo el sprite
    public FitMode fitMode = FitMode.Cover;

    public Vector2 extraPadding = Vector2.zero; // relleno extra en unidades de mundo

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (!targetCamera) targetCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (!sr || !sr.sprite || !targetCamera) return;

        // Tamaño del viewport de la cámara en unidades de mundo
        float height = targetCamera.orthographicSize * 2f;
        float width  = height * targetCamera.aspect;

        // Tamaño del sprite en unidades (según su PPU)
        float spriteW = sr.sprite.rect.width  / sr.sprite.pixelsPerUnit;
        float spriteH = sr.sprite.rect.height / sr.sprite.pixelsPerUnit;

        // Escala para cubrir o contener
        float scaleX = (width  + extraPadding.x) / spriteW;
        float scaleY = (height + extraPadding.y) / spriteH;
        float scale  = (fitMode == FitMode.Cover) ? Mathf.Max(scaleX, scaleY) : Mathf.Min(scaleX, scaleY);

        transform.localScale = new Vector3(scale, scale, 1f);

        // Centrar y pegar al z=0 (cámara típica en z=-10)
        if (followCamera)
        {
            var cp = targetCamera.transform.position;
            transform.position = new Vector3(cp.x, cp.y, 0f);
        }

        // Asegurar que quede detrás de todo
        sr.sortingOrder = -100;
    }

    void OnValidate()
    {
        if (!targetCamera) targetCamera = Camera.main;
        if (!sr) sr = GetComponent<SpriteRenderer>();
    }
}
