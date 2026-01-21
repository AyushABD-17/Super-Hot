using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController_Mobile : MonoBehaviour
{
    [Header("Move (Joystick)")]
    [SerializeField] private SimpleJoystick joystick;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("Shoot")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float bulletSpeed = 18f;
    [SerializeField] private float fireCooldown = 0.2f;

    private CharacterController cc;
    private Vector3 verticalVelocity;

    private float lastFireTime;
    private bool shootHeld;

    // for TimeManager activity
    private Vector2 lastMoveInput;

    private Collider[] myColliders;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        myColliders = GetComponentsInChildren<Collider>();
    }

    private void Update()
    {
        HandleMove();
        HandleShoot();
    }

    private void HandleMove()
    {
        Vector2 input = joystick != null ? joystick.InputVector : Vector2.zero;
        lastMoveInput = input;

        Vector3 move = (transform.right * input.x + transform.forward * input.y);
        if (move.sqrMagnitude > 1f) move.Normalize();

        Vector3 horizontal = move * moveSpeed;

        if (cc.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 velocity = horizontal + verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
    }

    private void HandleShoot()
    {
        if (!shootHeld) return;
        if (bulletPrefab == null || muzzle == null) return;

        if (Time.time >= lastFireTime + fireCooldown)
        {
            lastFireTime = Time.time;
            FireBullet();
        }
    }

    private void FireBullet()
    {
        Bullet b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Vector3 velocity = muzzle.forward * bulletSpeed;
        b.Init(velocity, transform, myColliders);
    }

    // Called by UI Button events
    public void ShootButtonDown() => shootHeld = true;
    public void ShootButtonUp() => shootHeld = false;

    // Used by TimeManager: only movement speeds up time
    public bool IsPlayerActive()
    {
        return lastMoveInput.sqrMagnitude > 0.001f;
    }
}
