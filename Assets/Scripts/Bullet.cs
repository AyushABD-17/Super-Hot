using UnityEngine;

/// <summary>
/// Physical projectile. Moves via Rigidbody velocity.
/// Designed to behave correctly under changing timeScale.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Bullet : MonoBehaviour
{
    [Header("Tuning")]
    [SerializeField] private float lifetime = 6f;
    [SerializeField] private float damage = 25f;

    private Rigidbody rb;
    private bool ownerIsPlayer;
    private float lifeTimer;

    // Shooter tracking to prevent self-hit and allow team logic
    private Transform owner;
    private int ownerLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    /// <summary>
    /// Initialize bullet velocity + owner. Call right after Instantiate.
    /// </summary>
    public void Init(Vector3 velocity, Transform ownerTransform, Collider[] ownerColliders)
    {
        owner = ownerTransform;
        ownerLayer = ownerTransform.gameObject.layer;

        ownerIsPlayer = ownerTransform.CompareTag("Player") || ownerTransform.gameObject.layer == LayerMask.NameToLayer("Player");


        rb.linearVelocity = velocity;

        // Prevent bullet from colliding with shooter colliders.
        // This is the most reliable way to avoid "shooting yourself".
        Collider myCol = GetComponent<Collider>();
        for (int i = 0; i < ownerColliders.Length; i++)
        {
            if (ownerColliders[i] != null)
                Physics.IgnoreCollision(myCol, ownerColliders[i], true);
        }
    }

    private void Update()
    {
        // Use scaled deltaTime so lifetime slows down in slow motion (SUPERHOT feel).
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Optional: simple "friendly fire" rule via layers
        // If owner is Player, don't damage Player layer, etc.
        int hitLayer = collision.gameObject.layer;

        // Example: prevent bullet from damaging same-layer targets
        if (hitLayer == ownerLayer)
        {
            Destroy(gameObject);
            return;
        }

        // Minimal damage handling (no UI, just health component if you add it)
        Health h = collision.collider.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);
        }

        if (h != null)
{
    h.TakeDamage(damage);

    // If this bullet belongs to player and it hit an enemy -> hit marker
    if (ownerIsPlayer && collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
    {
        HitMarkerUI ui = FindFirstObjectByType<HitMarkerUI>();
        if (ui != null) ui.Play();
    }
}


        Destroy(gameObject);
    }
}
