using UnityEngine;
using UnityEngine.SceneManagement;

namespace NetworkBreach.Core
{
    /// <summary>
    /// Placeholder scene-loading helper for the "Network Breach" project.
    ///
    /// Responsibility (future): central place that loads the 7 scenes by name
    /// or by Build Settings index, handles asynchronous (scene-by-scene)
    /// loading and keeps the loading order consistent with the Build Settings
    /// list.
    ///
    /// Current state: PLACEHOLDER ONLY. Synchronous loading only; no async
    /// loading, loading screens or scene-transition logic is implemented yet.
    /// </summary>
    public static class SceneLoader
    {
        /// <summary>Loads a scene by its name (must be in the Build Settings list).</summary>
        public static void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("[SceneLoader] Scene name is empty; ignoring request.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }

        /// <summary>Loads a scene by its index in the Build Settings scene list.</summary>
        public static void LoadScene(int buildIndex)
        {
            SceneManager.LoadScene(buildIndex);
        }

        /// <summary>Reloads the currently active scene (used for retries).</summary>
        public static void ReloadCurrentScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>Returns true when the given scene name is currently loaded.</summary>
        public static bool IsSceneLoaded(string sceneName)
        {
            return SceneManager.GetActiveScene().name == sceneName;
        }
    }
}
