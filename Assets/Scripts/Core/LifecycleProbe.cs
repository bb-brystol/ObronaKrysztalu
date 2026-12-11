using UnityEngine;

public class LifecycleProbe : MonoBehaviour
{
    [SerializeField] private bool logEvents = true;

    private int fixedSteps;
    private bool reported;

    private void Awake()
    {
        Report("Awake");
    }

    private void OnEnable()
    {
        Report("OnEnable");
    }

    private void Start()
    {
        Report("Start");
    }

    private void FixedUpdate()
    {
        fixedSteps++;
    }

    private void Update()
    {
        if (reported || Time.time < 1f) return;
        reported = true;
        Report("Update po 1 s, kroki FixedUpdate: " + fixedSteps);
    }

    private void OnDisable()
    {
        Report("OnDisable");
    }

    private void Report(string message)
    {
        if (logEvents) Debug.Log("LifecycleProbe " + message);
    }
}
