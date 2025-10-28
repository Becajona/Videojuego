using UnityEngine;

[ExecuteAlways]
public class HitboxDebug : MonoBehaviour
{
    public Color color = new Color(1f, 0f, 0f, 0.25f);

    void OnDrawGizmos()
    {
        var bc = GetComponent<BoxCollider2D>();
        if (!bc) return;

        Gizmos.color = color;
        Vector3 center = transform.TransformPoint(bc.offset);
        Vector3 size = Vector3.Scale(bc.size, transform.lossyScale);
        Gizmos.DrawCube(center, size);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}
