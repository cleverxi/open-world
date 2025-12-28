using UnityEngine;
using OpenWorldGame.Visuals;

namespace OpenWorldGame.World
{
    public sealed class BeginnerVillageBootstrap : MonoBehaviour
    {
        [SerializeField] private int houseCount = 8;
        [SerializeField] private float villageRadius = 22f;
        [SerializeField] private float safeZoneRadius = 10f;

        private const string RootName = "BeginnerVillage";

        private void Start()
        {
            if (GameObject.Find(RootName) != null)
            {
                return;
            }

            var root = new GameObject(RootName);
            var env = PrefabResolver.TryInstantiate("Prefabs/Environment/BeginnerVillage", "Environment", root.transform, Vector3.zero, Quaternion.identity);
            if (env == null)
            {
                CreateGround(root.transform);
                CreateRoad(root.transform);
                CreateHouses(root.transform);
                CreateTrees(root.transform);
            }
            CreateSpawnMarker(root.transform);
            CreateSafeZone(root.transform, safeZoneRadius);
            CreateMonsterSpawner(root.transform);
            EnsureDirectionalLight();
        }

        private static void CreateGround(Transform parent)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(parent, false);
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(6f, 1f, 6f);

            var renderer = ground.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(0.2f, 0.55f, 0.22f);
                renderer.sharedMaterial = mat;
            }
        }

        private static void CreateRoad(Transform parent)
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Plane);
            road.name = "Road";
            road.transform.SetParent(parent, false);
            road.transform.position = new Vector3(0f, 0.02f, 0f);
            road.transform.localScale = new Vector3(2.2f, 1f, 2.2f);

            var renderer = road.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(0.35f, 0.28f, 0.22f);
                renderer.sharedMaterial = mat;
            }
        }

        private void CreateHouses(Transform parent)
        {
            var rng = new System.Random(12345);
            var minDist = Mathf.Max(8f, safeZoneRadius + 4f);
            var maxDist = Mathf.Max(minDist + 2f, villageRadius);
            for (var i = 0; i < houseCount; i++)
            {
                var angle = (float)(rng.NextDouble() * Mathf.PI * 2f);
                var dist = Mathf.Lerp(minDist, maxDist, (float)rng.NextDouble());
                var pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

                var house = GameObject.CreatePrimitive(PrimitiveType.Cube);
                house.name = $"House_{i:00}";
                house.transform.SetParent(parent, false);
                house.transform.position = pos + new Vector3(0f, 1f, 0f);
                house.transform.localScale = new Vector3(3f, 2f, 3f);
                house.transform.rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);

                var roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                roof.name = "Roof";
                roof.transform.SetParent(house.transform, false);
                roof.transform.localPosition = new Vector3(0f, 1.35f, 0f);
                roof.transform.localScale = new Vector3(2f, 0.35f, 2f);
                roof.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

                ApplyColor(house, new Color(0.75f, 0.72f, 0.62f));
                ApplyColor(roof, new Color(0.45f, 0.18f, 0.12f));
            }
        }

        private void CreateTrees(Transform parent)
        {
            var rng = new System.Random(67890);
            for (var i = 0; i < 22; i++)
            {
                var angle = (float)(rng.NextDouble() * Mathf.PI * 2f);
                var dist = Mathf.Lerp(villageRadius + 4f, villageRadius + 20f, (float)rng.NextDouble());
                var pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

                var tree = new GameObject($"Tree_{i:00}");
                tree.transform.SetParent(parent, false);
                tree.transform.position = pos;

                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Trunk";
                trunk.transform.SetParent(tree.transform, false);
                trunk.transform.localPosition = new Vector3(0f, 1.1f, 0f);
                trunk.transform.localScale = new Vector3(0.35f, 1.1f, 0.35f);
                ApplyColor(trunk, new Color(0.35f, 0.22f, 0.15f));

                var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                canopy.name = "Canopy";
                canopy.transform.SetParent(tree.transform, false);
                canopy.transform.localPosition = new Vector3(0f, 2.55f, 0f);
                canopy.transform.localScale = Vector3.one * 2.2f;
                ApplyColor(canopy, new Color(0.18f, 0.55f, 0.2f));
            }
        }

        private static void CreateSpawnMarker(Transform parent)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "SpawnMarker";
            marker.transform.SetParent(parent, false);
            marker.transform.position = new Vector3(0f, 0.05f, 0f);
            marker.transform.localScale = new Vector3(1.6f, 0.05f, 1.6f);
            var markerCollider = marker.GetComponent<Collider>();
            if (markerCollider != null)
            {
                Destroy(markerCollider);
            }
            ApplyColor(marker, new Color(0.12f, 0.55f, 0.85f));
        }

        private static void CreateSafeZone(Transform parent, float radius)
        {
            var zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            zone.name = "SafeZone";
            zone.transform.SetParent(parent, false);
            zone.transform.position = new Vector3(0f, 0.02f, 0f);
            zone.transform.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
            var zoneCollider = zone.GetComponent<Collider>();
            if (zoneCollider != null)
            {
                Destroy(zoneCollider);
            }
            ApplyColor(zone, new Color(0.2f, 0.65f, 1.0f));
        }

        private void CreateMonsterSpawner(Transform parent)
        {
            var go = new GameObject("MonsterSpawner");
            go.transform.SetParent(parent, false);

            var spawner = go.AddComponent<MonsterSpawner>();
            var min = Mathf.Max(safeZoneRadius + 6f, 14f);
            var max = Mathf.Max(min + 2f, Mathf.Min(villageRadius + 18f, 28f));
            spawner.Configure(Vector3.zero, safeZoneRadius, min, max);
        }

        private static void EnsureDirectionalLight()
        {
            if (FindObjectOfType<Light>() != null)
            {
                return;
            }

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void ApplyColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            var mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            renderer.sharedMaterial = mat;
        }
    }
}
