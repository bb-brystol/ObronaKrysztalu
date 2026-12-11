using UnityEngine;

public class BuildCursor : MonoBehaviour
{
    const int Segments = 64;

    Transform marker;
    LineRenderer ring;

    public void Init()
    {
        marker = Models.Spawn("selection-a", transform, Vector3.zero);
        marker.gameObject.SetActive(false);
        GameObject ringObject = new GameObject("Zasieg");
        ringObject.transform.SetParent(transform, false);
        ring = ringObject.AddComponent<LineRenderer>();
        ring.useWorldSpace = false;
        ring.loop = true;
        ring.positionCount = Segments;
        ring.widthMultiplier = 0.06f;
        ring.material = Palette.Line();
        ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ring.receiveShadows = false;
        ringObject.SetActive(false);
    }

    public void Show(Vector3 position, float range, Color color, bool showMarker)
    {
        marker.gameObject.SetActive(showMarker);
        marker.position = position + Vector3.up * 0.02f;
        bool showRing = range > 0f;
        ring.gameObject.SetActive(showRing);
        if (!showRing) return;
        ring.transform.position = position + Vector3.up * 0.08f;
        ring.startColor = color;
        ring.endColor = color;
        for (int i = 0; i < Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * range, 0f, Mathf.Sin(angle) * range));
        }
    }

    public void Hide()
    {
        if (marker != null) marker.gameObject.SetActive(false);
        if (ring != null) ring.gameObject.SetActive(false);
    }
}
