using UnityEngine;

namespace NetworkBreach.Interaction
{
    /// <summary>
    /// Reusable, data-driven implementation of <see cref="IInteractable"/>.
    ///
    /// Attach this component (together with a collider) to any GameObject to
    /// make it interactable through <see cref="InteractionSystem"/>. All
    /// player-facing text is serialized, so designers can configure each
    /// object from the Inspector without touching code.
    ///
    /// The interaction behaviour in this phase is intentionally simple: the
    /// object logs its message to the Console and reports it through the
    /// system's events (see InteractionPrompt for the temporary display).
    /// Animation or stage-specific behaviour can be added later by extending
    /// <see cref="Interact"/> without changing the interaction system.
    /// </summary>
    public sealed class InteractableObject : MonoBehaviour, IInteractable
    {
        [Header("Interaction text")]
        [SerializeField]
        [Tooltip("Name shown in the interaction prompt.")]
        private string displayName = "Interactable";

        [SerializeField]
        [Tooltip("Instruction shown next to the display name.")]
        private string instruction = "Press E to interact";

        [SerializeField]
        [Tooltip("Short message shown after the object is interacted with.")]
        private string interactionMessage = string.Empty;

        public string DisplayName => displayName;

        public string Instruction => instruction;

        public string InteractionMessage => interactionMessage;

        /// <summary>
        /// Interaction behaviour for this object. Called once per E press by
        /// the InteractionSystem while this object is the active target.
        /// </summary>
        public void Interact()
        {
            // Temporary behaviour for this phase: make the interaction
            // observable in the Console. The message is also surfaced through
            // InteractionSystem.OnInteractionTriggered for the prompt.
            Debug.Log(string.Format("[Interactable] {0}: {1}", displayName, interactionMessage));
        }
    }
}
