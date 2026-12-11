using UnityEngine;

public class RotateMarker : MonoBehaviour
{
    [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 40f, 0f);
    [SerializeField, Min(0f)] private float bobHeight = 0.05f;
    [SerializeField, Min(0f)] private float bobSpeed = 2f;

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
        transform.localPosition = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }
}
