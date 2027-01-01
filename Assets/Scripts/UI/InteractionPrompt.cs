using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NetworkBreach.UI
{
    /// <summary>
    /// Temporary interaction prompt for Phase 2 (Unity 2022.1, classic UI).
    ///
    /// Subscribes to <see cref="InteractionSystem"/> events and displays:
    /// - the current target's display name and instruction while a valid
    ///   object is in range;
    /// - the target's interaction message for a few seconds after E is
    ///   pressed;
    /// - nothing when no valid object is available.
    ///
    /// This is a deliberately simple, replaceable stand-in for the final
    /// Persian UI: the prompt logic lives here (not in InteractionSystem),
    /// so swapping the Text element for Persian/RTL TMP text later only
    /// touches this component.
    /// </summary>
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        [Tooltip("Interaction system that raises the target/interaction events.")]
        private InteractionSystem interactionSystem;

        [SerializeField]
        [Tooltip("UI Text element that displays the prompt.")]
        private Text promptText;

        [Header("Display")]
        [SerializeField]
        [Tooltip("How long the interaction message stays visible, in seconds.")]
        private float messageDuration = 3f;

        private IInteractable currentTarget;
        private Coroutine messageCoroutine;

        private void OnEnable()
        {
            if (interactionSystem != null)
            {
                interactionSystem.OnTargetChanged += HandleTargetChanged;
                interactionSystem.OnInteractionTriggered += HandleInteractionTriggered;
            }
        }

        private void OnDisable()
        {
            if (interactionSystem != null)
            {
                interactionSystem.OnTargetChanged -= HandleTargetChanged;
                interactionSystem.OnInteractionTriggered -= HandleInteractionTriggered;
            }

            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
                messageCoroutine = null;
            }
        }

        private void Start()
        {
            // Start hidden until the system reports a target.
            ApplyTarget(null);
        }

        private void HandleTargetChanged(IInteractable target)
        {
            currentTarget = target;
            ApplyTarget(target);
        }

        private void HandleInteractionTriggered(IInteractable target)
        {
            if (target == null || string.IsNullOrEmpty(target.InteractionMessage))
            {
                return;
            }

            // Show the message, then revert to the current target's prompt.
            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
            }

            messageCoroutine = StartCoroutine(ShowMessage(target.InteractionMessage));
        }

        private IEnumerator ShowMessage(string message)
        {
            if (promptText != null)
            {
                promptText.text = message;
            }

            yield return new WaitForSeconds(messageDuration);

            ApplyTarget(currentTarget);
            messageCoroutine = null;
        }

        /// <summary>Applies the prompt text for the given target (empty hides it).</summary>
        private void ApplyTarget(IInteractable target)
        {
            if (promptText == null)
            {
                return;
            }

            promptText.text = target != null
                ? string.Format("{0} — {1}", target.DisplayName, target.Instruction)
                : string.Empty;
        }
    }
}
