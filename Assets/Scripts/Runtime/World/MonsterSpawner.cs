using UnityEngine;
using OpenWorldGame.Visuals;

namespace OpenWorldGame.World
{
    public sealed class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] private int maxAlive = 10;
        [SerializeField] private float spawnInterval = 2.5f;
        [SerializeField] private float spawnHeight = 1.0f;

        [SerializeField] private Vector3 center = Vector3.zero;
        [SerializeField] private float safeZoneRadius = 10f;
        [SerializeField] private float spawnRadiusMin = 14f;
        [SerializeField] private float spawnRadiusMax = 28f;

        private float _nextSpawnAt;
        private int _spawnIndex;
        private Transform _container;

        public void Configure(Vector3 newCenter, float newSafeZoneRadius, float newSpawnRadiusMin, float newSpawnRadiusMax)
        {
            center = newCenter;
            safeZoneRadius = Mathf.Max(0f, newSafeZoneRadius);
            spawnRadiusMin = Mathf.Max(safeZoneRadius + 0.1f, newSpawnRadiusMin);
            spawnRadiusMax = Mathf.Max(spawnRadiusMin + 0.1f, newSpawnRadiusMax);
        }

        private void Awake()
        {
            _container = new GameObject("Monsters").transform;
            _container.SetParent(transform, false);
            _nextSpawnAt = Time.time + 0.5f;
        }

        private void Update()
        {
            if (Time.time < _nextSpawnAt)
            {
                return;
            }

            _nextSpawnAt = Time.time + spawnInterval;

            if (CountAlive() >= maxAlive)
            {
                return;
            }

            SpawnGoblin();
        }

        private int CountAlive()
        {
            var count = 0;
            for (var i = 0; i < _container.childCount; i++)
            {
                var t = _container.GetChild(i);
                if (t != null && t.gameObject != null)
                {
                    count++;
                }
            }

            return count;
        }

        private void SpawnGoblin()
        {
            var radius = 0.35f;
            var color = new Color(0.1f, 0.85f, 0.2f);
            var pos = PickSpawnPosition();

            var monsterName = $"Goblin_{_spawnIndex:000}";
            _spawnIndex++;
            var monster = PrefabResolver.TryInstantiate("Prefabs/Monsters/Goblin", monsterName, _container, pos, Quaternion.identity);
            if (monster == null)
            {
                monster = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                monster.name = monsterName;
                monster.transform.SetParent(_container, false);
                monster.transform.position = pos;
            }

            monster.transform.localScale = Vector3.one * (radius * 2f);

            var rb = PrefabResolver.EnsureComponent<Rigidbody>(monster);
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            if (monster.GetComponent<Collider>() == null)
            {
                var sphere = monster.AddComponent<SphereCollider>();
                sphere.radius = 0.5f;
            }

            var ai = PrefabResolver.EnsureComponent<SimpleMonsterAI>(monster);
            ai.Configure(center, safeZoneRadius, 3.2f);

            var renderer = monster.GetComponent<Renderer>();
            if (renderer != null)
            {
                ApplyColor(monster, color);
            }
            else
            {
                PrefabResolver.ApplyTint(monster, color);
            }
        }

        private Vector3 PickSpawnPosition()
        {
            for (var attempts = 0; attempts < 20; attempts++)
            {
                var angle = Random.value * Mathf.PI * 2f;
                var dist = Mathf.Lerp(spawnRadiusMin, spawnRadiusMax, Random.value);
                var x = center.x + Mathf.Cos(angle) * dist;
                var z = center.z + Mathf.Sin(angle) * dist;
                var pos = new Vector3(x, spawnHeight, z);

                var flat = new Vector2(pos.x - center.x, pos.z - center.z);
                if (flat.magnitude <= safeZoneRadius)
                {
                    continue;
                }

                return pos;
            }

            return center + new Vector3(spawnRadiusMax, spawnHeight, 0f);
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

    public sealed class SimpleMonsterAI : MonoBehaviour
    {
        private Rigidbody _rb;
        private Vector3 _center;
        private float _safeZoneRadius;
        private float _moveSpeed;

        public void Configure(Vector3 center, float safeZoneRadius, float moveSpeed)
        {
            _center = center;
            _safeZoneRadius = Mathf.Max(0f, safeZoneRadius);
            _moveSpeed = Mathf.Max(0f, moveSpeed);
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            var player = FindObjectOfType<OpenWorldGame.Player.SimplePlayerController>();
            if (player == null)
            {
                return;
            }

            var toPlayer = player.transform.position - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.sqrMagnitude < 0.01f)
            {
                return;
            }

            var dir = toPlayer.normalized;
            var velocity = _rb.velocity;
            velocity.x = dir.x * _moveSpeed;
            velocity.z = dir.z * _moveSpeed;
            _rb.velocity = velocity;

            var flat = new Vector2(transform.position.x - _center.x, transform.position.z - _center.z);
            if (flat.magnitude < _safeZoneRadius)
            {
                var push = flat.sqrMagnitude > 0.0001f ? new Vector3(flat.x, 0f, flat.y).normalized : Vector3.forward;
                _rb.AddForce(push * 10f, ForceMode.Acceleration);
            }
        }
    }
}
