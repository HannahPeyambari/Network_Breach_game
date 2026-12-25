using UnityEngine;

namespace NetworkBreach.Camera
{
    /// <summary>
    /// Placeholder Follow camera for the "Network Breach" project.
    ///
    /// Responsibility (future): third-person Follow camera that smoothly
    /// trails the player at a configurable offset, with mouse-look rotation
    /// added later for looking around / steering the camera.
    ///
    /// Current state: PLACEHOLDER ONLY. Serialised configuration fields are
    /// ready; the smooth follow and mouse-look behaviours are NOT implemented.
    /// Attach this script to the main camera, assign the player target, then
    /// implement the movement in Update() once camera work starts.
    /// </summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        [Header("Follow settings (future: smooth follow)")]
        [SerializeField]
        [Tooltip("Object the camera follows (assign the player).")]
        private Transform target;

        [SerializeField]
        [Tooltip("World-space offset from the target.")]
        private Vector3 offset = new Vector3(0f, 3f, -6f);

        [SerializeField]
        [Tooltip("Smoothing speed of the follow movement (0 = snap instantly).")]
        private float smoothSpeed = 5f;

        [Header("Mouse rotation (future)")]
        [SerializeField]
        [Tooltip("Sensitivity of the future mouse-look rotation.")]
        private float mouseSensitivity = 2f;

        private void Update()
        {
            // TODO: smooth lerp toward (target.position + offset) and apply
            // mouse-driven yaw/pitch rotation. Not implemented in this
            // foundation.
        }
    }
}
