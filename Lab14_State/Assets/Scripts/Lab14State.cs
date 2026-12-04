using System;
using UnityEngine;

namespace Labs.State
{
    internal interface IState
    {
        string Name { get; }
        void Enter(Transform player);
        void Tick(Transform player, float age, float deltaTime);
        void Exit(Transform player);
    }

    internal abstract class PlayerState : IState
    {
        public abstract string Name { get; }
        public virtual void Enter(Transform player) { }
        public virtual void Tick(Transform player, float age, float deltaTime) { }
        public virtual void Exit(Transform player) { }
    }

    internal sealed class IdleState : PlayerState
    {
        public override string Name => "Idle";
    }

    internal sealed class RunState : PlayerState
    {
        public override string Name => "Run";

        public override void Tick(Transform player, float age, float deltaTime)
        {
            float x = Mathf.Clamp(player.position.x + 2 * deltaTime, -3, 3);
            player.position = new Vector3(x, player.position.y, player.position.z);
        }
    }

    internal sealed class JumpState : PlayerState
    {
        public override string Name => "Jump";
        private float ground;

        public override void Enter(Transform player) => ground = player.position.y;

        public override void Tick(Transform player, float age, float deltaTime)
            => player.position = new Vector3(player.position.x, ground + Mathf.Sin(Mathf.Clamp01(age) * Mathf.PI), player.position.z);

        public override void Exit(Transform player)
            => player.position = new Vector3(player.position.x, ground, player.position.z);
    }

    internal sealed class Player
    {
        private readonly Transform body;
        private readonly Action<string> log;
        private IState currentState;
        private float age;

        public Player(Transform body, Action<string> log)
        {
            this.body = body;
            this.log = log;
            Change(new IdleState());
        }

        public string State => currentState.Name;

        public void Change(IState next)
        {
            if (currentState != null)
            {
                currentState.Exit(body);
                log($"Exit {currentState.Name}");
            }

            currentState = next;
            age = 0;
            currentState.Enter(body);
            log($"Enter {currentState.Name}");
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            currentState.Tick(body, age, deltaTime);
            if (currentState is JumpState && age >= 1)
                Change(new IdleState());
        }
    }

    public sealed class Lab14State : LabPanel
    {
        [SerializeField] private Transform actor;
        private Player player;
        protected override string Title => "Lab 14 | State";

        public void Configure(Transform body) => actor = body;
        private void Start() => player = new Player(actor, Record);
        private void Update() => player.Tick(Time.deltaTime);

        protected override void DrawActions()
        {
            GUILayout.Label($"State: {player.State}");
            if (GUILayout.Button("Idle (I)") || Pressed(KeyCode.I))
                player.Change(new IdleState());
            if (GUILayout.Button("Run (R)") || Pressed(KeyCode.R))
                player.Change(new RunState());
            if (GUILayout.Button("Jump (Space)") || Pressed(KeyCode.Space))
                player.Change(new JumpState());
        }
    }
}

