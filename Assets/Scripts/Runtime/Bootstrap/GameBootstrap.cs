using UnityEngine;

namespace OpenWorldGame.Bootstrap
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (FindObjectOfType<GameBootstrap>() != null)
            {
                return;
            }

            var root = new GameObject(nameof(GameBootstrap));
            root.AddComponent<GameBootstrap>();
            DontDestroyOnLoad(root);
        }

        private void Awake()
        {
            EnsureComponentExists<OpenWorldGame.World.BeginnerVillageBootstrap>("WorldBootstrap");
            EnsureComponentExists<OpenWorldGame.Player.RaceSelectionUI>("RaceSelection");
        }

        private static void EnsureComponentExists<T>(string objectName) where T : Component
        {
            if (FindObjectOfType<T>() != null)
            {
                return;
            }

            var go = new GameObject(objectName);
            go.AddComponent<T>();
        }
    }
}
