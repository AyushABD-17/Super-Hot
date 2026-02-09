using UnityEngine;

public class GunPickup : MonoBehaviour
{
    [Header("Auto Pickup")]
    [SerializeField] private int ammoRefillAmount = 6;
    [SerializeField] private bool destroyAfterPickup = true;

    [Header("Colliders")]
    [SerializeField] private Collider physicsCollider; // IsTrigger OFF
    [SerializeField] private Collider pickupTrigger;   // IsTrigger ON (bigger)

    private bool canPickup;

    private void Awake()
    {
        canPickup = false;

        // Ensure correct collider modes
        if (physicsCollider != null)
        {
            physicsCollider.isTrigger = false;
            physicsCollider.enabled = true;
        }

        if (pickupTrigger != null)
        {
            pickupTrigger.isTrigger = true;
            pickupTrigger.enabled = false; // disabled while in enemy hand
        }
    }

    // Called from EnemyAI when enemy dies
    public void EnablePickup()
    {
        canPickup = true;
        if (pickupTrigger != null) pickupTrigger.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canPickup) return;
        if (!other.CompareTag("Player")) return;

        // PlayerController is usually on root, collider might be child
        PlayerController pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            pc.RefillAmmo(ammoRefillAmount);

            if (destroyAfterPickup)
                Destroy(gameObject); // remove gun after pickup
            else
            {
                // If you want gun to stay but not refill again:
                canPickup = false;
                if (pickupTrigger != null) pickupTrigger.enabled = false;
            }
        }
    }
}
