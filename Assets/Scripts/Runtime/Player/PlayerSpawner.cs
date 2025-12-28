using UnityEngine;
using OpenWorldGame.Visuals;

namespace OpenWorldGame.Player
{
    public sealed class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private float sphereRadius = 0.5f;

        public GameObject Spawn(RaceDefinition race, Vector3 position)
        {
            var existing = FindObjectOfType<SimplePlayerController>();
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            var radius = race != null && race.Radius > 0.01f ? race.Radius : sphereRadius;
            var playerName = race != null ? $"Player_{race.Name}" : "Player";
            var resourcesPath = race != null ? $"Prefabs/Players/{race.Id}" : null;
            var player = PrefabResolver.TryInstantiate(resourcesPath, playerName, null, position, Quaternion.identity);
            if (player == null)
            {
                player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                player.name = playerName;
                player.transform.position = position;
            }

            player.transform.localScale = Vector3.one * (radius * 2f);

            var rb = PrefabResolver.EnsureComponent<Rigidbody>(player);
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            PrefabResolver.EnsureComponent<SimplePlayerController>(player);

            if (player.GetComponent<Collider>() == null)
            {
                var capsule = player.AddComponent<CapsuleCollider>();
                capsule.direction = 1;
                capsule.center = new Vector3(0f, radius, 0f);
                capsule.height = radius * 2.2f;
                capsule.radius = radius * 0.6f;
            }

            var renderer = player.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = race.Color;
                renderer.sharedMaterial = mat;
            }
            else if (race != null)
            {
                PrefabResolver.ApplyTint(player, race.Color);
            }

            EnsureCamera(player.transform);

            return player;
        }

        private static void EnsureCamera(Transform target)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }

            var follow = cam.GetComponent<FollowCamera>();
            if (follow == null)
            {
                follow = cam.gameObject.AddComponent<FollowCamera>();
            }

            follow.Target = target;
        }
    }
}
