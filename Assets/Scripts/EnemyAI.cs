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

    [Header("Gun Drop")]
    [SerializeField] private GunPickup gunPickup;      // drag GunPrefab here
    [SerializeField] private Rigidbody gunRb;          // drag GunPrefab RB here
    [SerializeField] private Collider gunCol;          // drag GunPrefab collider here
    [SerializeField] private float dropForce = 1.5f;
    [SerializeField] private float dropTorque = 2.0f;



    private NavMeshAgent agent;
    private float lastFireTime;
    private Collider[] myColliders;

    [SerializeField] private Transform playerAimTarget;
    [SerializeField] private LevelController level;

    [Header("Audio")]
[SerializeField] private AudioSource deathAudio;

[SerializeField] private AudioSource gunShotAudio;


    private bool dead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        myColliders = GetComponentsInChildren<Collider>();
    }
    
    private void Update()
    {
        if (Time.frameCount % 5 != 0) return;
        if (dead || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        bool canFollow = dist <= followRange;
        bool canShoot = dist <= stopDistance + 2f;

        if (canFollow)
        {
            if (canShoot)
            {
                agent.isStopped = true;
                agent.ResetPath();
                TryShoot();
            }
            else
            {
                agent.isStopped = false;
                agent.stoppingDistance = stopDistance;
                agent.SetDestination(player.position);
            }

            // Face player
            Vector3 flatDir = player.position - transform.position;
            flatDir.y = 0f;
            if (flatDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(flatDir),
                    10f * Time.deltaTime
                );
        }
        else
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        // Animator
        if (anim != null)
        {
            float speed = agent.isStopped ? 0f : agent.velocity.magnitude;
            anim.SetFloat(speedParam, speed);
            anim.SetBool(isShootingParam, canFollow && canShoot);
        }
    }

    private void DropGun()
    {
        if (gunPickup == null) return;

        Transform gunT = gunPickup.transform;

        // Detach from hand so it stays in world
        gunT.SetParent(null);

        // Enable pickup + physics
        gunPickup.EnablePickup();

        if (gunCol != null) gunCol.enabled = true;

        if (gunRb != null)
        {
            gunRb.isKinematic = false;
            gunRb.useGravity = true;

            // Small toss so it doesn’t look stuck
            gunRb.AddForce((transform.forward + Vector3.up) * dropForce, ForceMode.Impulse);
            gunRb.AddTorque(Random.insideUnitSphere * dropTorque, ForceMode.Impulse);
        }
    }


    private void TryShoot()
{
    if (bulletPrefab == null || muzzle == null || playerAimTarget == null) return;

    if (Time.time >= lastFireTime + fireCooldown)
    {
        lastFireTime = Time.time;

        Bullet b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Vector3 dir = (playerAimTarget.position - muzzle.position).normalized;
        Vector3 velocity = dir * bulletSpeed;
        b.Init(velocity, transform, myColliders);

        // 🔊 ENEMY GUNSHOT SOUND
        if (gunShotAudio != null)
            gunShotAudio.PlayOneShot(gunShotAudio.clip);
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
    if (level != null)
    level.OnEnemyKilled();

    // 🔊 Enemy death sound
    if (deathAudio != null)
        deathAudio.PlayOneShot(deathAudio.clip);

    if (agent != null)
    {
        agent.isStopped = true;
        agent.enabled = false;
    }

    if (anim != null)
    {
        anim.SetTrigger(dieTrigger);
    }

    DropGun();

    ScoreManager.Instance.AddEnemyKilled();

    Destroy(gameObject, 2f); // delay so sound can play
}


}
