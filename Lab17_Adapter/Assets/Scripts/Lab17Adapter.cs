using System;
using UnityEngine;

namespace Labs.Adapter
{
    internal sealed class OldInputSystem
    {
        public int GetMovementCode(string key)
        {
            switch (key)
            {
                case "LEFT": return 10;
                case "RIGHT": return 20;
                default: return 0;
            }
        }
    }

    internal interface IInputController
    {
        Vector3 GetOffset(bool right);
    }

    internal sealed class LegacyInputAdapter : IInputController
    {
        private readonly OldInputSystem legacy = new();
        public Vector3 GetOffset(bool right)
        {
            int code = legacy.GetMovementCode(right ? "RIGHT" : "LEFT");
            switch (code)
            {
                case 10: return Vector3.left;
                case 20: return Vector3.right;
                default: return Vector3.zero;
            }
        }
    }

    internal sealed class NewInputController : IInputController
    {
        public Vector3 GetOffset(bool right) => right ? Vector3.right : Vector3.left;
    }

    internal sealed class PlayerMovement
    {
        private readonly Transform player;
        public PlayerMovement(Transform player) => this.player = player;
        public IInputController Controller { private get; set; } = new LegacyInputAdapter();
        public void Move(bool right) => player.position += Controller.GetOffset(right);
    }

    public sealed class Lab17Adapter : LabPanel
    {
        [SerializeField] private Transform actor;
        private PlayerMovement movement;
        private string inputName = "Legacy through adapter";
        protected override string Title => "Lab 17 | Adapter";

        public void Configure(Transform body) => actor = body;
        private void Start() => movement = new PlayerMovement(actor);

        protected override void DrawActions()
        {
            GUILayout.Label($"Input: {inputName} | X: {actor.position.x:F1}");
            if (GUILayout.Button("Use legacy input"))
                Select(new LegacyInputAdapter(), "Legacy through adapter");
            if (GUILayout.Button("Use new input"))
                Select(new NewInputController(), "New controller");
            if (GUILayout.Button("Move left") || Pressed(KeyCode.LeftArrow))
                Move(false);
            if (GUILayout.Button("Move right") || Pressed(KeyCode.RightArrow))
                Move(true);
        }

        private void Select(IInputController controller, string name)
        {
            movement.Controller = controller;
            inputName = name;
            Record($"Selected: {name}");
        }

        private void Move(bool right)
        {
            movement.Move(right);
            Record($"{inputName}: X = {actor.position.x:F1}");
        }
    }
}

