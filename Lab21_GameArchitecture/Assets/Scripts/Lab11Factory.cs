using System;
using System.Collections.Generic;
using UnityEngine;

namespace Labs.Factory
{
    [Serializable]
    public struct EnemyEntry
    {
        public string Type;
        public GameObject Prefab;
    }

    public abstract class EnemyCreator
    {
        public abstract GameObject CreateEnemy(string type);
    }

    public sealed class EnemySpawner : EnemyCreator
    {
        private readonly Dictionary<string, GameObject> prefabs = new();

        public EnemySpawner(IEnumerable<EnemyEntry> entries)
        {
            foreach (EnemyEntry entry in entries)
                prefabs.Add(entry.Type, entry.Prefab);
        }

        public override GameObject CreateEnemy(string type)
        {
            if (!prefabs.TryGetValue(type, out GameObject prefab))
                throw new ArgumentException($"Unknown enemy: {type}", nameof(type));

            return UnityEngine.Object.Instantiate(prefab);
        }
    }

    public sealed class Lab11Factory : LabPanel
    {
        [SerializeField] private EnemyEntry[] entries;
        private EnemyCreator spawner;
        private int created;

        protected override string Title => "Lab 11 | Factory Method";

        public void Configure(EnemyEntry[] configuration) => entries = configuration;

        private void Start() => spawner = new EnemySpawner(entries);

        protected override void DrawActions()
        {
            foreach (EnemyEntry entry in entries)
            {
                if (!GUILayout.Button($"Spawn {entry.Type}"))
                    continue;

                GameObject enemy = spawner.CreateEnemy(entry.Type);
                enemy.transform.position = new Vector3(created % 4 * 1.45f - 1.5f, 0.8f, (created / 4) % 3 * 1.4f);
                enemy.name = $"{entry.Type} #{++created}";
                Record($"Created {enemy.name}");
            }
        }
    }
}


