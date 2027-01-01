using UnityEngine;

namespace NetworkBreach.Player
{
    /// <summary>
    /// Third-person player controller for Arin (آرین).
    ///
    /// Movement is WASD, computed relative to the Follow camera's orientation
    /// (the camera's forward/right axes are projected onto the XZ plane). The
    /// CharacterController handles collisions with the floor and walls, so Arin
    /// cannot fall through the floor or walk through geometry, and slides
    /// naturally along walls.
    ///
    /// Input uses the classic Input Manager (Unity 2022.1, no Input System
    /// package): Horizontal / Vertical axes for movement, Escape to toggle
    /// cursor lock. The camera itself is rotated by CameraFollow.
    /// </summary>
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField]
        [Tooltip("Maximum walk speed in meters per second.")]
        private float moveSpeed = 6f;

        [SerializeField]
        [Tooltip("How quickly horizontal velocity reaches moveSpeed (responsive but smooth).")]
        private float acceleration = 12f;

        [SerializeField]
        [Tooltip("How much horizontal control is kept while airborne (0..1).")]
        private float airControl = 0.5f;

        [Header("Gravity")]
        [SerializeField]
        [Tooltip("Gravity acceleration applied while not grounded.")]
        private float gravity = 9.81f;

        [Header("Camera reference (drives camera-relative movement)")]
        [SerializeField]
        [Tooltip("Follow camera transform. Leave empty to look up a Main Camera by tag.")]
        private Transform cameraTransform;

        [SerializeField]
        [Tooltip("Tag/name used to find the camera when cameraTransform is empty.")]
        private string cameraLookupName = "MainCamera";

        private CharacterController characterController;
        private Transform activeCameraTransform;

        /// <summary>Current world-space velocity applied to the CharacterController.</summary>
        private Vector3 velocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (characterController == null)
            {
                Debug.LogError("[PlayerController] CharacterController component is missing on Arin.");
            }
        }

        private void Start()
        {
            // Resolve the camera transform: explicit reference first, then a
            // tag lookup as fallback so the movement still works if the
            // serialized reference is cleared in the Inspector.
            if (cameraTransform != null)
            {
                activeCameraTransform = cameraTransform;
            }
            else
            {
                activeCameraTransform = FindCameraTransform();
            }
        }

        private void Update()
        {
            ToggleCursorLock();
            Move();
        }

        /// <summary>
        /// Escape toggles the cursor between locked (gameplay) and unlocked
        /// (look around / release mouse). While locked, the follow camera uses
        /// mouse movement for rotation (see CameraFollow).
        /// </summary>
        private void ToggleCursorLock()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked
                    ? CursorLockMode.None
                    : CursorLockMode.Locked;
            }
        }

        private Transform FindCameraTransform()
        {
            GameObject cameraObject = GameObject.Find(cameraLookupName);
            if (cameraObject == null)
            {
                // Fallback: any active camera in the scene.
                Camera mainCamera = Camera.main;
                return mainCamera != null ? mainCamera.transform : null;
            }

            return cameraObject.transform;
        }

        private void Move()
        {
            if (characterController == null)
            {
                return;
            }

            // Classic Input Manager axes: Horizontal = A(-)/D(+), Vertical = S(-)/W(+).
            Vector3 inputDirection = new Vector3(
                Input.GetAxis("Horizontal"),
                0f,
                Input.GetAxis("Vertical"));

            Vector3 moveDirection;
            if (inputDirection.sqrMagnitude > 0.0001f)
            {
                inputDirection.Normalize();

                // Project the camera's orientation onto the XZ plane so WASD
                // is relative to where the camera is looking. W moves away
                // from the camera, D moves to the camera's right, and so on.
                if (activeCameraTransform != null)
                {
                    Vector3 cameraForward = activeCameraTransform.forward;
                    cameraForward.y = 0f;
                    cameraForward.Normalize();

                    // Right vector perpendicular to the camera's forward (right-handed).
                    Vector3 cameraRight = Vector3.Cross(cameraForward, Vector3.up).normalized;

                    moveDirection = (cameraRight * inputDirection.x)
                        + (cameraForward * inputDirection.z);
                }
                else
                {
                    // Fallback: move relative to the character's own facing.
                    moveDirection = new Vector3(inputDirection.x, 0f, inputDirection.z);
                }
            }
            else
            {
                moveDirection = Vector3.zero;
            }

            // Responsive horizontal acceleration: smooth the velocity toward
            // the target speed. Reduced control while airborne.
            Vector3 targetVelocity = moveDirection * moveSpeed;
            float control = characterController.isGrounded ? 1f : airControl;
            velocity.x = Mathf.Lerp(velocity.x, targetVelocity.x, acceleration * Time.deltaTime * control);
            velocity.z = Mathf.Lerp(velocity.z, targetVelocity.z, acceleration * Time.deltaTime * control);

            // Gravity and grounded detection: CharacterController.isGrounded
            // (respects the component's slope limit) keeps Arin grounded on
            // the floor and stops the fall while standing on it.
            if (!characterController.isGrounded)
            {
                velocity.y -= gravity * Time.deltaTime;
            }

            // CharacterController performs the actual movement and collision
            // response (slides along walls, steps over small steps).
            characterController.Move(velocity * Time.deltaTime);
        }
    }
}
