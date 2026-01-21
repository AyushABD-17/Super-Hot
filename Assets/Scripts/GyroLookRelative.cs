using UnityEngine;

public class GyroLookRelative : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;

    [Header("Sensitivity")]
    [SerializeField] private float yawSensitivity = 2.2f;
    [SerializeField] private float pitchSensitivity = 2.2f;
    [SerializeField] private float pitchClamp = 85f;

    [Header("Smoothing")]
    [SerializeField] private float smooth = 12f;

    [Header("Invert")]
    [SerializeField] private bool invertPitch = true;

    private bool gyroOk;
    private float pitch;
    private float yaw;

    // For smoothing
    private float yawSmoothed;
    private float pitchSmoothed;

    private void Awake()
    {
        gyroOk = SystemInfo.supportsGyroscope;
        if (gyroOk) Input.gyro.enabled = true;
        else Debug.LogWarning("Gyroscope not supported.");
    }

    private void Start()
    {
        yaw = transform.eulerAngles.y;
        yawSmoothed = yaw;
        pitch = 0f;
        pitchSmoothed = pitch;
    }

    private void Update()
    {
        if (!gyroOk || cameraPivot == null) return;

        // rotationRateUnbiased is better for "relative" feel
        Vector3 rr = Input.gyro.rotationRateUnbiased;

        float dt = Time.unscaledDeltaTime; // not affected by timeScale
        float yawDelta = rr.y * yawSensitivity;
        float pitchDelta = rr.x * pitchSensitivity * (invertPitch ? 1f : -1f);

        yaw += yawDelta;
        pitch -= pitchDelta;
        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);

        // Smooth output
        float t = 1f - Mathf.Exp(-smooth * dt);
        yawSmoothed = Mathf.LerpAngle(yawSmoothed, yaw, t);
        pitchSmoothed = Mathf.Lerp(pitchSmoothed, pitch, t);

        transform.rotation = Quaternion.Euler(0f, yawSmoothed, 0f);
        cameraPivot.localRotation = Quaternion.Euler(pitchSmoothed, 0f, 0f);
    }

    public void RecenterYaw()
    {
        yaw = transform.eulerAngles.y;
        yawSmoothed = yaw;
    }
}
