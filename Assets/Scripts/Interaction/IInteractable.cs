namespace NetworkBreach.Interaction
{
    /// <summary>
    /// Contract for any object Arin can interact with (Unity 2022.1,
    /// no external dependencies).
    ///
    /// Any MonoBehaviour implementing this interface can be detected and
    /// activated by <see cref="InteractionSystem"/> without the system
    /// knowing anything about the object's concrete type, which keeps
    /// interaction behaviour modular and reusable across future stages.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Human-readable name shown in the interaction prompt.</summary>
        string DisplayName { get; }

        /// <summary>Short instruction shown next to the display name, e.g. "Press E to interact".</summary>
        string Instruction { get; }

        /// <summary>
        /// Optional message shown after the object is interacted with.
        /// May be empty when the object has no message to display.
        /// </summary>
        string InteractionMessage { get; }

        /// <summary>
        /// Called once per E key press while this object is the active
        /// interaction target. The object owns its own interaction behaviour.
        /// </summary>
        void Interact();
    }
}
