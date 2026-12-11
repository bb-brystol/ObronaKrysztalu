using UnityEngine;

public class MoveToPoint : MonoBehaviour
{
    [SerializeField] private Vector3 target;
    [SerializeField, Min(0.1f)] private float speed = 6f;
    [SerializeField] private bool hideOnArrival = true;

    public bool Arrived { get; private set; }

    public void Go(Vector3 point, float moveSpeed)
    {
        target = point;
        speed = moveSpeed;
        enabled = true;
    }

    private void OnEnable()
    {
        Arrived = false;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.Rotate(0f, 360f * Time.deltaTime, 0f);
        if (Vector3.Distance(transform.position, target) > 0.01f) return;
        Arrived = true;
        enabled = false;
        if (hideOnArrival) gameObject.SetActive(false);
    }
}
