using UnityEngine;

public class CameraRig : MonoBehaviour
{
    [SerializeField, Range(20f, 85f)] private float pitch = 52f;
    [SerializeField, Range(20f, 90f)] private float fieldOfView = 60f;

    public Camera Cam { get; private set; }
    public bool Orbit { get; set; }
    public bool AllowInput { get; set; }

    Vector3 focus;
    Vector3 minBound;
    Vector3 maxBound;
    float yaw = 45f;
    float targetYaw = 45f;
    float distance = 14f;
    float targetDistance = 14f;
    float maxDistance = 40f;
    float shake;

    public void Init()
    {
        gameObject.tag = "MainCamera";
        Cam = GetComponent<Camera>();
        if (Cam == null) Cam = gameObject.AddComponent<Camera>();
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.fieldOfView = fieldOfView;
        Cam.nearClipPlane = 0.1f;
        Cam.farClipPlane = 300f;
        if (GetComponent<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
    }

    float DistanceScale
    {
        get { return Mathf.Tan(20f * Mathf.Deg2Rad) / Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad); }
    }

    public void Frame(Vector3 center, int width, int height)
    {
        focus = center;
        minBound = new Vector3(-2f, 0f, -2f);
        maxBound = new Vector3(width + 1f, 0f, height + 1f);
        float size = Mathf.Max(width, height);
        targetDistance = (size * 0.95f + 3f) * DistanceScale;
        maxDistance = (size * 1.4f + 6f) * DistanceScale;
        distance = targetDistance;
        yaw = 45f;
        targetYaw = 45f;
        Apply();
    }

    public void SetSky(Color color)
    {
        if (Cam != null) Cam.backgroundColor = color;
        RenderSettings.fogColor = color;
    }

    public void Shake(float amount)
    {
        shake = Mathf.Max(shake, amount);
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        if (Orbit)
        {
            targetYaw += 6f * dt;
        }
        else if (AllowInput)
        {
            float horizontal = 0f;
            float vertical = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical += 1f;
            Vector3 move = Quaternion.Euler(0f, yaw, 0f) * new Vector3(horizontal, 0f, vertical);
            focus += move * (distance * 0.8f) * dt;
            if (Input.GetMouseButton(2))
            {
                Vector3 drag = Quaternion.Euler(0f, yaw, 0f) * new Vector3(-Input.GetAxis("Mouse X"), 0f, -Input.GetAxis("Mouse Y"));
                focus += drag * distance * 0.04f;
            }
            focus.x = Mathf.Clamp(focus.x, minBound.x, maxBound.x);
            focus.z = Mathf.Clamp(focus.z, minBound.z, maxBound.z);
            if (Input.GetKeyDown(KeyCode.Q)) targetYaw += 90f;
            if (Input.GetKeyDown(KeyCode.E)) targetYaw -= 90f;
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f) targetDistance = Mathf.Clamp(targetDistance - scroll * 1.8f * DistanceScale, 6f * DistanceScale, maxDistance);
        }
        float blend = 1f - Mathf.Exp(-10f * dt);
        yaw = Mathf.LerpAngle(yaw, targetYaw, blend);
        distance = Mathf.Lerp(distance, targetDistance, blend);
        shake = Mathf.Max(0f, shake - dt);
        Apply();
    }

    void Apply()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rotation;
        Vector3 jitter = shake > 0f ? Random.insideUnitSphere * shake * 0.5f : Vector3.zero;
        transform.position = focus - rotation * Vector3.forward * distance + jitter;
        RenderSettings.fogStartDistance = distance * 1.3f;
        RenderSettings.fogEndDistance = distance * 3f;
    }
}
