using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 6f;
    [SerializeField] private float damage = 100f;
    [SerializeField] private GameObject hitEffectPrefab;

    private Rigidbody rb;
    private float lifeTimer;

    private Transform owner;
    private int ownerLayer;
    private bool ownerIsPlayer;
    private Collider col;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        col.isTrigger = false; // force
    }

    public void Init(Vector3 velocity, Transform ownerTransform, Collider[] ownerColliders)
    {
        owner = ownerTransform;
        ownerLayer = ownerTransform.gameObject.layer;

        ownerIsPlayer =
            ownerTransform.CompareTag("Player") ||
            ownerTransform.gameObject.layer == LayerMask.NameToLayer("Player");

        rb.linearVelocity = velocity; // ✅ FIXED

        for (int i = 0; i < ownerColliders.Length; i++)
        {
            if (ownerColliders[i] != null)
                Physics.IgnoreCollision(col, ownerColliders[i], true);
        }
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifetime)
            Destroy(gameObject);
    }

   private void OnCollisionEnter(Collision collision)
{
    ContactPoint contact = collision.contacts[0];

    // 🔥 Spawn hit effect
    if (hitEffectPrefab != null)
    {
        GameObject effect = Instantiate(
            hitEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );

        Destroy(effect, 1f);
    }

    // Damage logic
    Health h = collision.collider.GetComponentInParent<Health>();
    if (h != null)
    {
        h.TakeDamage(damage);
    }

    Destroy(gameObject);
}

}
