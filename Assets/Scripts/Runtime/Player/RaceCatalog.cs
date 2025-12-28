using System;
using System.Collections.Generic;
using UnityEngine;

namespace OpenWorldGame.Player
{
    [Serializable]
    public sealed class RaceDefinition
    {
        public string Id;
        public string Name;
        public Color Color;
        public float Radius;
    }

    public static class RaceCatalog
    {
        public static IReadOnlyList<RaceDefinition> InitialFour { get; } = new List<RaceDefinition>
        {
            new RaceDefinition { Id = "beast", Name = "兽", Color = new Color(0.2f, 0.75f, 0.25f), Radius = 0.65f },
            new RaceDefinition { Id = "human", Name = "人", Color = new Color(0.85f, 0.85f, 0.85f), Radius = 0.55f },
            new RaceDefinition { Id = "angel", Name = "天使", Color = new Color(0.75f, 0.9f, 1.0f), Radius = 0.5f },
            new RaceDefinition { Id = "demon", Name = "恶魔", Color = new Color(0.75f, 0.15f, 0.25f), Radius = 0.6f }
        };
    }
}
