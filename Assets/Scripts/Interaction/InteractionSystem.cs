using System;
using UnityEngine;

namespace NetworkBreach.Interaction
{
    /// <summary>
    /// Core interaction system for Arin (Unity 2022.1, classic Input Manager).
    ///
    /// Responsibilities:
    /// - Detect interactable objects (any <see cref="IInteractable"/>) within a
    ///   configurable distance using a sphere overlap query.
    /// - Prefer the object closest to the center of the player's view.
    /// - Block interaction through walls/geometry (line-of-sight check).
    /// - Keep the current target updated as Arin moves and looks around.
    /// - Activate the current target once per E key press (Input
    ///   GetKeyDown(KeyCode.E) — a held key does not repeat).
    ///
    /// Detection uses Physics.OverlapSphere to gather colliders within range,
    /// then, for each interactable candidate, a Physics.Linecast from the
    /// player's eye to the object confirms a clear line of sight. Among the
    /// visible candidates, the one whose direction from the eye is most
    /// aligned with the Follow camera's forward direction (i.e. closest to
    /// the center of the screen) is selected. This is the 2022.1-compatible
    /// way to combine range, line-of-sight and center-of-view selection
    /// without a new Input System or any third-party dependency.
    ///
    /// The system is intentionally UI-agnostic: it raises events
    /// (OnTargetChanged / OnInteractionTriggered) that a prompt or the final
    /// Persian UI can subscribe to. No singleton is used; attach this
    /// component to the player GameObject.
    /// </summary>
    public sealed class InteractionSystem : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField]
        [Tooltip("Maximum distance from the player at which interaction is possible.")]
        private float interactionDistance = 4f;

        [SerializeField]
        [Tooltip("Height above the player's pivot the detection sphere is centered at (eye height).")]
        private float rayOriginHeight = 0.6f;

        [SerializeField]
        [Tooltip(
            "Layer mask for interactable objects. Default layer (1<<0) keeps " +
            "test objects on the Default layer; geometry on included layers " +
            "still blocks the line of sight.")]
        private LayerMask interactableLayers = 1;

        [SerializeField]
        [Tooltip("Optional explicit camera for the view direction. Leave empty to use Camera.main.")]
        private Camera playerCamera;

        /// <summary>Raised when the active interaction target changes (or becomes null).</summary>
        public event Action<IInteractable> OnTargetChanged;

        /// <summary>Raised once each time the active target is interacted with via E.</summary>
        public event Action<IInteractable> OnInteractionTriggered;

        /// <summary>The currently active interaction target, or null when nothing is in range.</summary>
        public IInteractable CurrentTarget => currentTarget;

        private IInteractable currentTarget;
        private Camera activeCamera;

        private void Awake()
        {
            // Fall back to the main camera so the view direction follows the
            // Follow camera without a mandatory Inspector reference.
            activeCamera = playerCamera != null ? playerCamera : Camera.main;
        }

        private void Update()
        {
            UpdateTarget();
            HandleInteractionKey();
        }

        /// <summary>
        /// Re-detects the interaction target every frame so the available
        /// object follows Arin's movement and the camera's look direction.
        /// </summary>
        private void UpdateTarget()
        {
            IInteractable detected = DetectTarget();

            // Only raise the event when the target actually changes, to avoid
            // redundant prompt updates every frame.
            if (!ReferenceEquals(detected, currentTarget))
            {
                currentTarget = detected;
                OnTargetChanged?.Invoke(currentTarget);
            }
        }

        /// <summary>
        /// Gathers interactables within range, filters by line of sight, and
        /// returns the one closest to the center of the player's view.
        /// </summary>
        private IInteractable DetectTarget()
        {
            Vector3 eyePosition = transform.position + Vector3.up * rayOriginHeight;
            Vector3 viewDirection = activeCamera != null ? activeCamera.transform.forward : transform.forward;

            // Range query: every collider within interactionDistance of the eye.
            Collider[] nearby = Physics.OverlapSphere(
                eyePosition,
                interactionDistance,
                interactableLayers);

            IInteractable best = null;
            float bestViewScore = 0f;

            foreach (Collider collider in nearby)
            {
                // The player's own collider must not be considered.
                if (collider.gameObject == gameObject)
                {
                    continue;
                }

                IInteractable candidate = collider.GetComponent<IInteractable>();
                if (candidate == null)
                {
                    // Walls, floor and other props are not interactable.
                    continue;
                }

                // Only objects in front of the view direction can be targets.
                Vector3 directionToObject = (candidate.transform.position - eyePosition).normalized;
                float viewScore = Vector3.Dot(directionToObject, viewDirection);
                if (viewScore <= 0f)
                {
                    continue;
                }

                // Line of sight: nothing may block the view to the object.
                if (!HasLineOfSight(eyePosition, candidate.transform.position, collider))
                {
                    continue;
                }

                // Highest view score = closest to the center of the screen.
                if (viewScore > bestViewScore)
                {
                    bestViewScore = viewScore;
                    best = candidate;
                }
            }

            return best;
        }

        /// <summary>
        /// Returns true when the straight line from the eye to the object is
        /// not blocked by any collider other than the target itself.
        /// </summary>
        private bool HasLineOfSight(Vector3 from, Vector3 to, Collider target)
        {
            RaycastHit hit;
            if (Physics.Linecast(from, to, out hit))
            {
                // The first thing the line meets must be the target collider;
                // any other collider (a wall, for example) blocks the view.
                return ReferenceEquals(hit.collider, target);
            }

            return true;
        }

        /// <summary>
        /// Handles the E interaction key. GetKeyDown guarantees a single
        /// activation per press; a held E does not repeat. With no valid
        /// target the press is ignored.
        /// </summary>
        private void HandleInteractionKey()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (currentTarget != null)
                {
                    currentTarget.Interact();
                    OnInteractionTriggered?.Invoke(currentTarget);
                }
            }
        }
    }
}
