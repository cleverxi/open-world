using UnityEngine;

namespace OpenWorldGame.Visuals
{
    public static class PrefabResolver
    {
        public static GameObject TryInstantiate(string resourcesPath, string name, Transform parent, Vector3 position, Quaternion rotation)
        {
            if (string.IsNullOrWhiteSpace(resourcesPath))
            {
                return null;
            }

            var prefab = Resources.Load<GameObject>(resourcesPath);
            if (prefab == null)
            {
                return null;
            }

            var go = Object.Instantiate(prefab, position, rotation, parent);
            if (!string.IsNullOrWhiteSpace(name))
            {
                go.name = name;
            }

            return go;
        }

        public static T EnsureComponent<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            if (c != null)
            {
                return c;
            }

            return go.AddComponent<T>();
        }

        public static void ApplyTint(GameObject go, Color color)
        {
            var renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers == null || renderers.Length == 0)
            {
                return;
            }

            var block = new MaterialPropertyBlock();
            for (var i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null)
                {
                    continue;
                }

                r.GetPropertyBlock(block);
                block.SetColor("_Color", color);
                block.SetColor("_BaseColor", color);
                r.SetPropertyBlock(block);
            }
        }
    }
}

