using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class CrystalGate : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float radius = 0.6f;
    [SerializeField] private string model = "tower-round-crystals";
    [SerializeField] private Transform modelRoot;

    public void Place(Vector3 position)
    {
        transform.position = position;
        SphereCollider area = GetComponent<SphereCollider>();
        area.isTrigger = true;
        area.radius = radius;
        area.center = new Vector3(0f, 0.4f, 0f);
        Models.Spawn(model, modelRoot != null ? modelRoot : transform, Vector3.zero);
        ProjectLayers.Apply(transform, ProjectLayers.Gameplay);
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject actor = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!actor.CompareTag(ProjectLayers.EnemyTag)) return;
        if (actor.TryGetComponent(out Enemy enemy)) enemy.ReachCrystal();
    }
}
