using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Animator")]
    [SerializeField] private Animator anim; // assign Mixamo Animator (on model)
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string isShootingParam = "IsShooting";
    [SerializeField] private string dieTrigger = "Die";

    [Header("Combat")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float bulletSpeed = 14f;
    [SerializeField] private float fireCooldown = 0.8f;

    [Header("Ranges")]
    [SerializeField] private float followRange = 25f;
    [SerializeField] private float stopDistance = 10f;

    private NavMeshAgent agent;
    private float lastFireTime;
    private Collider[] myColliders;

    private bool dead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        myColliders = GetComponentsInChildren<Collider>();
    }

    private void Update()
    {
        if (dead || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        bool canFollow = dist <= followRange;
        bool canShoot = dist <= stopDistance + 2f;

        if (canFollow)
        {
            agent.isStopped = false;
            agent.stoppingDistance = stopDistance;
            agent.SetDestination(player.position);

            // Face the player
            Vector3 flatDir = player.position - transform.position;
            flatDir.y = 0f;
            if (flatDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flatDir), 10f * Time.deltaTime);

            // Shoot when in range
            if (canShoot)
                TryShoot();
        }
        else
        {
            agent.isStopped = true;
        }

        // Drive animations
        if (anim != null)
        {
            anim.SetFloat(speedParam, agent.velocity.magnitude);
            anim.SetBool(isShootingParam, canFollow && canShoot);
        }
    }

    private void TryShoot()
    {
        if (bulletPrefab == null || muzzle == null) return;

        if (Time.time >= lastFireTime + fireCooldown)
        {
            lastFireTime = Time.time;

            Bullet b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
            Vector3 velocity = muzzle.forward * bulletSpeed;
            b.Init(velocity, transform, myColliders);
        }
    }

    /// <summary>
    /// Called when enemy dies (from Health).
    /// Stops AI + triggers death animation.
    /// </summary>
    public void Die()
    {
        if (dead) return;
        dead = true;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (anim != null)
        {
            anim.SetBool(isShootingParam, false);
            anim.SetTrigger(dieTrigger);
        }

        // Disable colliders to avoid further interactions
        foreach (var c in myColliders)
            if (c != null) c.enabled = false;
    }
}
