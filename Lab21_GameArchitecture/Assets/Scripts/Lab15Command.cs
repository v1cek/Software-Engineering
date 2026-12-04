using System.Collections.Generic;
using UnityEngine;

namespace Labs.Command
{
    internal interface ICommand
    {
        void Execute();
        void Undo();
    }

    internal sealed class MoveCommand : ICommand
    {
        private readonly Transform actor;
        private readonly Vector3 offset;
        private Vector3 previousPosition;

        public MoveCommand(Transform actor, Vector3 offset)
        {
            this.actor = actor;
            this.offset = offset;
        }

        public void Execute()
        {
            previousPosition = actor.position;
            actor.position += offset;
        }

        public void Undo() => actor.position = previousPosition;
    }

    internal sealed class CommandInvoker
    {
        private readonly Stack<ICommand> history = new();
        private readonly Stack<ICommand> redo = new();

        public int Count => history.Count;

        public void Execute(ICommand command)
        {
            command.Execute();
            history.Push(command);
            redo.Clear();
        }

        public bool Undo()
        {
            if (history.Count == 0)
                return false;

            ICommand command = history.Pop();
            command.Undo();
            redo.Push(command);
            return true;
        }

        public bool Redo()
        {
            if (redo.Count == 0)
                return false;

            ICommand command = redo.Pop();
            command.Execute();
            history.Push(command);
            return true;
        }

        public void Clear()
        {
            history.Clear();
            redo.Clear();
        }
    }

    public sealed class Lab15Command : LabPanel
    {
        [SerializeField] private Transform actor;
        private readonly CommandInvoker invoker = new();
        protected override string Title => "Lab 15 | Command";

        public void Configure(Transform body) => actor = body;

        protected override void DrawActions()
        {
            GUILayout.Label($"Position X: {actor.position.x:F1} | History: {invoker.Count}");
            if (GUILayout.Button("Move left"))
                Move(Vector3.left);
            if (GUILayout.Button("Move right"))
                Move(Vector3.right);
            if (GUILayout.Button("Undo"))
                Record(invoker.Undo() ? $"Undo: X = {actor.position.x:F1}" : "Undo history is empty");
            if (GUILayout.Button("Redo"))
                Record(invoker.Redo() ? $"Redo: X = {actor.position.x:F1}" : "Redo history is empty");
            if (GUILayout.Button("Clear history"))
            {
                invoker.Clear();
                Record("History cleared");
            }
        }

        private void Move(Vector3 offset)
        {
            invoker.Execute(new MoveCommand(actor, offset));
            Record($"Move: X = {actor.position.x:F1}, history = {invoker.Count}");
        }
    }
}

