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
    [SerializeField] private float damage = 100f;

    private Rigidbody rb;
    private float lifeTimer;

    // Shooter tracking
    private Transform owner;
    private int ownerLayer;
    private bool ownerIsPlayer;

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

        ownerIsPlayer =
            ownerTransform.CompareTag("Player") ||
            ownerTransform.gameObject.layer == LayerMask.NameToLayer("Player");

        // ✅ Unity Rigidbody uses velocity
        rb.linearVelocity = velocity;

        // Prevent bullet from colliding with shooter colliders.
        Collider myCol = GetComponent<Collider>();
        for (int i = 0; i < ownerColliders.Length; i++)
        {
            if (ownerColliders[i] != null)
                Physics.IgnoreCollision(myCol, ownerColliders[i], true);
        }
    }

    private void Update()
    {
        // Lifetime slows in slow-mo (SUPERHOT feel)
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifetime)
            Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        int hitLayer = collision.gameObject.layer;

        // Prevent damaging same-layer targets (friendly fire off)
        if (hitLayer == ownerLayer)
        {
            Destroy(gameObject);
            return;
        }

        // Damage if health exists
        Health h = collision.collider.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);

            // Hit marker only when player's bullet hits enemy
            if (ownerIsPlayer && hitLayer == LayerMask.NameToLayer("Enemy"))
            {
                HitMarkerUI ui = FindFirstObjectByType<HitMarkerUI>();
                if (ui != null) ui.Play();
            }
        }

        Destroy(gameObject);
    }
}
