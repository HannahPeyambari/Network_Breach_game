using UnityEngine;

namespace NetworkBreach.Interaction
{
    /// <summary>
    /// Placeholder interaction system for the "Network Breach" project.
    ///
    /// Responsibility (future): Hybrid interaction model. The player presses
    /// E to interact with objects within a proximity radius; interactions
    /// trigger simple animations and/or UI responses (e.g. inspecting a
    /// suspicious message, opening a terminal).
    ///
    /// Current state: PLACEHOLDER ONLY. Configuration fields and a static
    /// hook are ready; proximity detection, the E-key input and interaction
    /// behaviours are NOT implemented.
    /// </summary>
    public sealed class InteractionSystem : MonoBehaviour
    {
        [Header("Interaction settings (future: E-key proximity)")]
        [SerializeField]
        [Tooltip("Maximum distance from which the player can interact.")]
        private float interactionDistance = 3f;

        private void Update()
        {
            // TODO: detect the closest interactable within interactionDistance
            // and trigger it on the E key press (hybrid: animation + UI).
            // Not implemented in this foundation.
        }

        /// <summary>
        /// Static hook used by future interactables to report that they were
        /// interacted with. Placeholder for the event/callback wiring that
        /// will be added with the interaction implementation.
        /// </summary>
        /// <param name="target">The interactable GameObject that was used.</param>
        public static void TriggerInteraction(GameObject target)
        {
            // TODO: route interaction events to UIManager / animations.
        }
    }
}
