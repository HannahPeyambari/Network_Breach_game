using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace NetworkBreach.UI
{
    /// <summary>
    /// Placeholder UI manager for the "Network Breach" project.
    ///
    /// Responsibility (future): owns all UI panels, Persian (Farsi) text
    /// rendering, RTL layout and transitions between menu and in-game UI.
    /// Persian text uses TextMeshPro; RTL alignment is applied to every panel.
    ///
    /// Current state: PLACEHOLDER ONLY. The TextMeshPro dependency is already
    /// declared and the helper below shows the intended pattern; actual
    /// panels, font assignment and RTL setup are NOT implemented. Owner-
    /// supplied Persian fonts should be placed in Assets/UI/Fonts first.
    /// </summary>
    public sealed class UIManager : MonoBehaviour
    {
        [Header("References (future: assign UI panels here)")]
        [SerializeField]
        private Canvas mainCanvas;

        [SerializeField]
        [Tooltip("Default Persian font asset, once the owner supplies one in Assets/UI/Fonts.")]
        private TMP_FontAsset persianFont;

        private void Start()
        {
            // TODO: apply the Persian font to all TMP text elements and set
            // RTL alignment on the panels once UI is built.
        }

        /// <summary>
        /// Placeholder helper that will set text alignment on a UI graphic
        /// (Text or TextMeshPro). RTL panels will use Right alignment.
        /// </summary>
        /// <param name="graphic">UI graphic whose alignment is set.</param>
        /// <param name="rightToLeft">True for Persian RTL text, false for LTR.</param>
        public static void SetTextDirection(Graphic graphic, bool rightToLeft)
        {
            // TODO: implement alignment switching once panels exist.
        }
    }
}
