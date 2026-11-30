using UnityEngine;

public class Crouch : MonoBehaviour
{
    public KeyCode key = KeyCode.LeftControl;

    [Header("Movement")]
    public FirstPersonMovement movement;
    public float movementSpeed = 2f;   // fart når crouched

    [Header("Head / Camera")]
    public Transform head;
    public float crouchOffset = 0.4f;  // hvor meget kameraet skal ned
    public float crouchSmooth = 10f;
    float defaultHeadY;

    [Header("Collider")]
    public CapsuleCollider col;
    float defaultColHeight;
    float defaultColCenterY;

    public bool IsCrouched { get; private set; }

    // Events til FirstPersonAudio
    public event System.Action CrouchStart, CrouchEnd;

    void Reset()
    {
        movement = GetComponentInParent<FirstPersonMovement>();
        head = GetComponentInChildren<Camera>().transform;
        col = GetComponentInChildren<CapsuleCollider>();
    }

    void Start()
    {
        if (head != null)
            defaultHeadY = head.localPosition.y;

        if (col != null)
        {
            defaultColHeight = col.height;
            defaultColCenterY = col.center.y;
        }
    }

    void LateUpdate()
    {
        bool crouchInput = Input.GetKey(key);

        // Skift crouch-state og speedOverride
        if (crouchInput && !IsCrouched)
        {
            IsCrouched = true;
            SetSpeedOverrideActive(true);
            CrouchStart?.Invoke();
        }
        else if (!crouchInput && IsCrouched)
        {
            IsCrouched = false;
            SetSpeedOverrideActive(false);
            CrouchEnd?.Invoke();
        }

        // Kamera-bevægelse
        if (head != null)
        {
            float targetHeadY = IsCrouched
                ? defaultHeadY - crouchOffset
                : defaultHeadY;

            Vector3 headPos = head.localPosition;
            headPos.y = Mathf.Lerp(headPos.y, targetHeadY, Time.deltaTime * crouchSmooth);
            head.localPosition = headPos;
        }

        // Collider-bevægelse
        if (col != null)
        {
            float targetHeight = IsCrouched
                ? defaultColHeight - crouchOffset
                : defaultColHeight;

            col.height = Mathf.Lerp(col.height, targetHeight, Time.deltaTime * crouchSmooth);

            float targetCenterY = targetHeight * 0.5f;
            Vector3 center = col.center;
            center.y = Mathf.Lerp(center.y, targetCenterY, Time.deltaTime * crouchSmooth);
            col.center = center;
        }
    }

    // Speed override som i dit originale script
    void SetSpeedOverrideActive(bool state)
    {
        if (movement == null)
            return;

        if (state)
        {
            if (!movement.speedOverrides.Contains(SpeedOverride))
                movement.speedOverrides.Add(SpeedOverride);
        }
        else
        {
            if (movement.speedOverrides.Contains(SpeedOverride))
                movement.speedOverrides.Remove(SpeedOverride);
        }
    }

    float SpeedOverride() => movementSpeed;
}
