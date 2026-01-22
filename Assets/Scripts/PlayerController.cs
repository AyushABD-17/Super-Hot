using UnityEngine;

/// <summary>
/// Simple FPS controller using CharacterController.
/// Also supports SUPERHOT activity detection + physical bullet shooting.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] private Transform cameraPivot; // assign CameraPivot
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float pitchClamp = 85f;

    [Header("Move")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("Shoot")]
    [SerializeField] private Transform muzzle;        // assign Muzzle
    [SerializeField] private Bullet bulletPrefab;     // assign Bullet prefab
    [SerializeField] private float bulletSpeed = 18f;
    [SerializeField] private float fireCooldown = 0.2f;

    private CharacterController cc;

    private float pitch;
    private Vector3 verticalVelocity;

    private float lastFireTime;

    // For TimeManager activity detection
    private Vector2 lastLookDelta;
    private Vector2 lastMoveInput;

    // Cache colliders for ignore-collision on bullet spawn
    private Collider[] myColliders;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        myColliders = GetComponentsInChildren<Collider>();

        // Lock cursor for FPS feel
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
        HandleShoot();
    }

    private void HandleLook()
    {
        float mx = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float my = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        lastLookDelta = new Vector2(mx, my);

        // Yaw rotates player body
        transform.Rotate(Vector3.up * mx);

        // Pitch rotates camera pivot
        pitch -= my;
        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        lastMoveInput = new Vector2(x, z);

        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        Vector3 horizontal = move * moveSpeed;

        if (cc.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f; // small stick-to-ground

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 velocity = horizontal + verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
    }

    private void HandleShoot()
    {
        if (bulletPrefab == null || muzzle == null) return;

        if (Input.GetMouseButton(0) && Time.time >= lastFireTime + fireCooldown)
        {
            lastFireTime = Time.time;
            FireBullet();
        }
    }

    private void FireBullet()
    {
        Bullet b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);

        // Make sure bullet is on Bullet layer (optional safety)
        b.gameObject.layer = LayerMask.NameToLayer("Bullet");

        Vector3 velocity = muzzle.forward * bulletSpeed;
        b.Init(velocity, transform, myColliders);
    }


    public bool IsPlayerActive()
    {

        bool moving = lastMoveInput.sqrMagnitude > 0.001f;



        return moving;
    }
}
