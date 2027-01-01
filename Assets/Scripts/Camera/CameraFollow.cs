using UnityEngine;

namespace NetworkBreach.Camera
{
    /// <summary>
    /// Smooth third-person Follow camera for Arin (آرین).
    ///
    /// The camera orbits behind the target at a fixed offset and smoothly
    /// trails it. Mouse input rotates the camera around the target:
    /// horizontal mouse movement orbits left/right, vertical mouse movement
    /// tilts up/down, clamped so the camera cannot flip over.
    ///
    /// The camera orientation is the single source of truth for the player's
    /// movement direction (PlayerController projects the camera's forward/
    /// right onto the XZ plane), so camera rotation and movement direction
    /// stay coupled — the camera never moves or rotates independently of
    /// where the player is intended to go.
    ///
    /// Input uses the classic Input Manager (Unity 2022.1, no Input System
    /// package): Mouse X / Mouse Y axes, right mouse button (Input
    /// GetMouseButton(1)) or cursor-locked state enable rotation.
    /// </summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        [Header("Follow")]
        [SerializeField]
        [Tooltip("Object the camera follows and orbits around (assign Arin).")]
        private Transform target;

        [SerializeField]
        [Tooltip("Camera offset from the target, in the camera's yaw-rotated space.")]
        private Vector3 offset = new Vector3(0f, 3f, -6f);

        [SerializeField]
        [Tooltip("Position smoothing speed (higher = snappier follow).")]
        private float smoothSpeed = 8f;

        [SerializeField]
        [Tooltip("Look point height above the target's pivot.")]
        private float lookHeight = 1.5f;

        [SerializeField]
        [Tooltip("Minimum camera height so it never goes below the ground.")]
        private float minHeightAboveGround = 0.5f;

        [Header("Mouse rotation")]
        [SerializeField]
        [Tooltip("Mouse look sensitivity.")]
        private float mouseSensitivity = 2f;

        [SerializeField]
        [Tooltip("Lowest vertical camera angle in degrees (looking down).")]
        private float minPitch = -50f;

        [SerializeField]
        [Tooltip("Highest vertical camera angle in degrees (looking up).")]
        private float maxPitch = 30f;

        /// <summary>Current camera orbit rotation: (pitch, yaw, 0) in degrees.</summary>
        private Vector3 currentRotation;

        private Transform activeTarget;

        private void Start()
        {
            if (target != null)
            {
                activeTarget = target;
            }
            else
            {
                // Fallback lookup so the camera keeps working if the
                // serialized reference is cleared in the Inspector.
                GameObject arin = GameObject.Find("Arin");
                if (arin != null)
                {
                    activeTarget = arin.transform;
                    target = activeTarget;
                }
            }

            // Start from the scene-authored rotation to avoid an initial snap.
            currentRotation = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0f);
        }

        private void LateUpdate()
        {
            RotateWithMouse();
            FollowTarget();
        }

        /// <summary>
        /// Rotates the camera orbit with the mouse. Rotation is active while
        /// the cursor is locked (normal gameplay) or while the right mouse
        /// button is held (Input.GetMouseButton(1)).
        /// </summary>
        private void RotateWithMouse()
        {
            bool rotating = Cursor.lockState == CursorLockMode.Locked
                || Input.GetMouseButton(1);
            if (!rotating)
            {
                return;
            }

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            currentRotation.y += mouseX;
            currentRotation.x -= mouseY;

            // Clamp the vertical angle so the camera cannot flip over.
            currentRotation.x = Mathf.Clamp(currentRotation.x, minPitch, maxPitch);
        }

        private void FollowTarget()
        {
            if (activeTarget == null)
            {
                return;
            }

            // Orbit position: rotate the offset by the camera's yaw so the
            // camera swings around the target, then smooth the position for
            // a comfortable trailing feel.
            Quaternion yawRotation = Quaternion.Euler(0f, currentRotation.y, 0f);
            Vector3 desiredPosition = activeTarget.position + yawRotation * offset;
            Vector3 smoothedPosition = Vector3.Lerp(
                transform.position,
                desiredPosition,
                Mathf.Clamp01(smoothSpeed * Time.deltaTime));

            // Keep the camera above the ground.
            if (smoothedPosition.y < minHeightAboveGround)
            {
                smoothedPosition.y = minHeightAboveGround;
            }

            transform.position = smoothedPosition;

            // Always look at the target; keep the mouse-controlled (clamped)
            // pitch while the yaw stays aimed at the target.
            Vector3 lookPoint = activeTarget.position + Vector3.up * lookHeight;
            transform.LookAt(lookPoint);

            Vector3 finalEuler = transform.eulerAngles;
            finalEuler.x = currentRotation.x;
            transform.rotation = Quaternion.Euler(finalEuler);
        }
    }
}
