using UnityEngine;

namespace AlBorg
{
    // Starts the game from any scene, including an empty one. That keeps the
    // project free of hand-made scene files.
    public static class Boot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Launch()
        {
            if (Object.FindFirstObjectByType<Game>() != null) return;
            GameObject go = new GameObject("AlBorg");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<Game>();
        }
    }
}
