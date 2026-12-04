using System;
using System.Collections.Generic;
using Labs.Command;
using Labs.Factory;
using UnityEngine;

namespace Labs.Architecture
{
    internal interface IEnemyState
    {
        string Name { get; }
        void UpdateView(Transform body);
    }

    internal sealed class Patrol : IEnemyState
    {
        public string Name => "Patrol";
        public void UpdateView(Transform body) => body.rotation = Quaternion.identity;
    }

    internal sealed class Attack : IEnemyState
    {
        public string Name => "Attack";
        public void UpdateView(Transform body) => body.rotation = Quaternion.Euler(0, 45, 18);
    }

    internal sealed class Enemy
    {
        private readonly Transform body;
        private IEnemyState state = new Patrol();

        public Enemy(Transform body) => this.body = body;

        public void ReactTo(Transform player, Action<string> publish)
        {
            IEnemyState next = Vector3.Distance(body.position, player.position) < 1.8f
                ? new Attack()
                : new Patrol();

            if (next.Name == state.Name)
                return;

            state = next;
            state.UpdateView(body);
            publish($"{body.name}: {state.Name}");
        }
    }

    internal sealed class GameFacade
    {
        private readonly Lab21GameManager manager;
        private readonly EnemySpawner factory;
        private readonly CommandInvoker commands = new();
        private readonly List<Enemy> enemies = new();
        private readonly Transform player;
        private readonly Transform enemyGroup;
        private bool started;

        public GameFacade(Lab21GameManager manager, EnemySpawner factory, Transform player, Transform enemyGroup)
        {
            this.manager = manager;
            this.factory = factory;
            this.player = player;
            this.enemyGroup = enemyGroup;
        }

        public void StartGame()
        {
            if (started)
                return;

            started = true;
            manager.Publish("Game started");
        }

        public void SpawnEnemy()
        {
            if (!started || enemies.Count >= 4)
                return;

            GameObject body = factory.CreateEnemy("Goblin");
            body.name = $"Goblin #{enemies.Count + 1}";
            body.transform.SetParent(enemyGroup);
            body.transform.position = new Vector3(2.5f, 0.75f, enemies.Count * 1.2f);
            var enemy = new Enemy(body.transform);
            enemies.Add(enemy);
            manager.Publish($"Factory spawned {body.name}: Patrol");
            UpdateStates();
        }

        public void MovePlayer()
        {
            if (!started)
                return;

            commands.Execute(new MoveCommand(player, Vector3.right));
            manager.Publish($"Command moved player: X = {player.position.x:F1}");
            UpdateStates();
        }

        public void UndoLastAction()
        {
            if (!commands.Undo())
            {
                manager.Publish("Undo history is empty");
                return;
            }

            manager.Publish($"Undo restored X = {player.position.x:F1}");
            UpdateStates();
        }

        private void UpdateStates()
        {
            foreach (Enemy enemy in enemies)
                enemy.ReactTo(player, manager.Publish);
        }
    }

    public sealed class Lab21Architecture : LabPanel
    {
        [SerializeField] private Transform actor;
        [SerializeField] private Transform enemies;
        [SerializeField] private EnemyEntry goblin;
        private Lab21GameManager manager;
        private GameFacade game;

        protected override string Title => "Lab 21 | Game Architecture";

        public void Configure(Transform player, Transform enemyGroup, EnemyEntry entry)
        {
            actor = player;
            enemies = enemyGroup;
            goblin = entry;
        }

        private void Start()
        {
            manager = Lab21GameManager.Instance;
            manager.Changed += Record;
            game = new GameFacade(manager, new EnemySpawner(new[] { goblin }), actor, enemies);
            game.StartGame();
        }

        private void OnDestroy()
        {
            if (manager != null)
                manager.Changed -= Record;
        }

        protected override void DrawActions()
        {
            if (GUILayout.Button("Spawn enemy"))
                game.SpawnEnemy();
            if (GUILayout.Button("Move player right"))
                game.MovePlayer();
            if (GUILayout.Button("Undo last action"))
                game.UndoLastAction();
        }
    }
}

