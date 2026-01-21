using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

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

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        myColliders = GetComponentsInChildren<Collider>();
    }

    private void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= followRange)
        {
            agent.isStopped = false;
            agent.stoppingDistance = stopDistance;
            agent.SetDestination(player.position);

            // Face the player (keep it simple)
            Vector3 flatDir = player.position - transform.position;
            flatDir.y = 0f;
            if (flatDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flatDir), 10f * Time.deltaTime);

            if (dist <= stopDistance + 2f)
                TryShoot();
        }
        else
        {
            agent.isStopped = true;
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
}
