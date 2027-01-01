using UnityEngine;

namespace NetworkBreach.Core
{
    /// <summary>
    /// Placeholder GameManager for the "Network Breach" project.
    ///
    /// Responsibility (future): owns global, scene-independent state such as
    /// game state (menu / in-game / paused), save data and cross-scene
    /// services. It is created once and persists across scene loads.
    ///
    /// Current state: PLACEHOLDER ONLY. It only registers itself and boots the
    /// starting scene through the SceneLoader. No gameplay, save or state
    /// logic is implemented yet.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        /// <summary>Active global GameManager instance (set on first Awake).</summary>
        public static GameManager Instance { get; private set; }

        [SerializeField]
        [Tooltip("First scene loaded when the game starts (must exist in Build Settings).")]
        private string startSceneName = "MainMenu";

        private void Awake()
        {
            // Simple singleton: keep one instance alive across scene loads.
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // Placeholder boot flow: load the start scene.
            // Scene flow (menu -> stages -> final scene) will be driven from
            // here once missions/stages are implemented.
            SceneLoader.LoadScene(startSceneName);
        }
    }
}
