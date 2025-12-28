using UnityEngine;

namespace OpenWorldGame.Player
{
    public sealed class RaceSelectionUI : MonoBehaviour
    {
        [SerializeField] private Vector3 spawnPosition = new Vector3(0f, 1f, 0f);

        private RaceDefinition[] _options;
        private bool _chosen;
        private PlayerSpawner _spawner;

        private void Awake()
        {
            var list = RaceCatalog.InitialFour;
            _options = new RaceDefinition[list.Count];
            for (var i = 0; i < list.Count; i++)
            {
                _options[i] = list[i];
            }
            _spawner = FindObjectOfType<PlayerSpawner>();
            if (_spawner == null)
            {
                var go = new GameObject("PlayerSpawner");
                _spawner = go.AddComponent<PlayerSpawner>();
            }
        }

        private void OnGUI()
        {
            if (_chosen)
            {
                return;
            }

            var screenW = Screen.width;
            var screenH = Screen.height;

            var panelW = Mathf.Min(680f, screenW * 0.9f);
            var panelH = 220f;
            var panelX = (screenW - panelW) * 0.5f;
            var panelY = (screenH - panelH) * 0.5f;

            GUI.Box(new Rect(panelX, panelY, panelW, panelH), "选择种族");

            var padding = 16f;
            var columns = Mathf.Max(1, _options.Length);
            var buttonW = (panelW - padding * 2f - 12f * (columns - 1f)) / columns;
            var buttonH = 120f;
            var buttonY = panelY + 64f;

            for (var i = 0; i < _options.Length; i++)
            {
                var opt = _options[i];
                var x = panelX + padding + i * (buttonW + 12f);

                var prevColor = GUI.color;
                GUI.color = opt.Color;
                var pressed = GUI.Button(new Rect(x, buttonY, buttonW, buttonH), opt.Name);
                GUI.color = prevColor;

                if (pressed)
                {
                    _chosen = true;
                    _spawner.Spawn(opt, spawnPosition);
                }
            }
        }
    }
}
