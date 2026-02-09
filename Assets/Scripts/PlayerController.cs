using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Hit Effects")]
    [SerializeField] private float hitShakeDuration = 0.15f;
    [SerializeField] private float hitShakeStrength = 0.2f;

    [Header("Audio")]
    [SerializeField] private AudioSource gunShotAudio;
    [SerializeField] private AudioSource emptyMagAudio;
    [SerializeField] private float emptyClickCooldown = 0.3f;
    private float lastEmptyClickTime;

    [Header("Look")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 2.0f;
    [SerializeField] private float pitchClamp = 85f;

    [Header("Move")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 8f;

    [Header("Shoot")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float bulletSpeed = 18f;
    [SerializeField] private float fireCooldown = 0.2f;

    [Header("Ammo")]
    [SerializeField] private int maxAmmo = 12;
    [SerializeField] private int ammo = 12;

    [Header("UI")]
    [SerializeField] private GameObject outOfAmmoText;

    private CharacterController cc;
    private float pitch;
    private Vector3 verticalVelocity;
    private float lastFireTime;

    private Vector3 originalCamLocalPos;
    private Quaternion originalCamLocalRot;
    private float shakeTimer;

    private Vector2 lastMoveInput;
    private Collider[] myColliders;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        myColliders = GetComponentsInChildren<Collider>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        originalCamLocalPos = cameraPivot.localPosition;
        originalCamLocalRot = cameraPivot.localRotation;
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
        HandleShoot();
        HandleShake();
    }

    // ---------------- SHAKE ----------------
    private void HandleShake()
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;

            Vector3 posOffset = Random.insideUnitSphere * hitShakeStrength;
            float rotZ = Random.Range(-2f, 2f);

            cameraPivot.localPosition = originalCamLocalPos + posOffset;
            cameraPivot.localRotation = originalCamLocalRot * Quaternion.Euler(0f, 0f, rotZ);
        }
        else
        {
            cameraPivot.localPosition = originalCamLocalPos;
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    public void PlayHitEffect(bool isDeath = false)
    {
        shakeTimer = isDeath ? hitShakeDuration * 2f : hitShakeDuration;
    }

    // ---------------- LOOK ----------------
    private void HandleLook()
    {
        float mx = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float my = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mx);

        pitch -= my;
        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);
    }

    // ---------------- MOVE ----------------
    private void HandleMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        lastMoveInput = new Vector2(x, z);

        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        Vector3 horizontal = move * moveSpeed;

        if (cc.isGrounded)
        {
            if (verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
                verticalVelocity.y = jumpForce;
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        cc.Move((horizontal + verticalVelocity) * Time.deltaTime);
    }

    // ---------------- SHOOT ----------------
    private void HandleShoot()
    {
        if (bulletPrefab == null || muzzle == null) return;

        if (ammo <= 0)
        {
            if (outOfAmmoText != null)
                outOfAmmoText.SetActive(true);
            return;
        }

        if (outOfAmmoText != null)
            outOfAmmoText.SetActive(false);

        if (Input.GetMouseButton(0) && Time.time >= lastFireTime + fireCooldown)
        {
            lastFireTime = Time.time;
            FireBullet();
            gunShotAudio?.Play();
        }
    }

public bool IsPlayerActive()
    {

        bool moving = lastMoveInput.sqrMagnitude > 0.001f;



        return moving;
    }

    private void FireBullet()
    {
        Bullet b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        b.Init(muzzle.forward * bulletSpeed, transform, myColliders);
        ammo--;
    }

    // ---------------- PUBLIC ----------------
    public void RefillAmmo(int amount)
    {
        ammo = Mathf.Clamp(ammo + amount, 0, maxAmmo);
    }

    public int GetAmmo() => ammo;
}
