using UnityEngine;

namespace NetworkBreach.Player
{
    /// <summary>
    /// Placeholder PlayerController for the "Network Breach" project.
    ///
    /// Responsibility (future): third-person player movement, standing,
    /// camera-relative WASD locomotion, input handling and animation triggers.
    /// The camera-relative direction is computed from the Follow camera's
    /// forward/right axes, and the player model is a third-person avatar.
    ///
    /// Current state: PLACEHOLDER ONLY. This script attaches to the player
    /// GameObject and carries configuration fields; no movement, input or
    /// animation logic is implemented yet.
    /// </summary>
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement (future: camera-relative WASD)")]
        [SerializeField]
        [Tooltip("Base walk speed in meters per second.")]
        private float moveSpeed = 5f;

        [SerializeField]
        [Tooltip("Base turn speed in degrees per second.")]
        private float rotationSpeed = 90f;

        [Header("Camera reference (future: injected by CameraFollow)")]
        [SerializeField]
        private Transform cameraTransform;

        private void Start()
        {
            // TODO: initialise movement state, input actions and animation
            // parameters here once movement is implemented.
        }

        private void Update()
        {
            // TODO: read WASD input, convert it to the Follow camera's
            // relative plane, apply velocity to this Transform and drive the
            // animation state. Not implemented in this foundation.
        }

        private void LateUpdate()
        {
            // TODO: keep the camera anchored behind the player (third-person
            // layout). Camera logic itself lives in CameraFollow.
        }
    }
}
