using System;
using System.Collections.Generic;
using UnityEngine;

namespace Labs.Composite
{
    internal interface IGameComponent
    {
        void Render();
    }

    internal sealed class Group : IGameComponent
    {
        private readonly List<IGameComponent> children = new();

        public void Add(IGameComponent component) => children.Add(component);

        public void Render()
        {
            foreach (IGameComponent child in children)
                child.Render();
        }
    }

    internal sealed class Enemy : IGameComponent
    {
        private readonly Action<string> log;
        public Enemy(Action<string> log) => this.log = log;
        public void Render() => log("Render Enemy");
    }

    internal sealed class Tree : IGameComponent
    {
        private readonly Action<string> log;
        public Tree(Action<string> log) => this.log = log;
        public void Render() => log("Render Tree");
    }

    internal sealed class Building : IGameComponent
    {
        private readonly Action<string> log;
        public Building(Action<string> log) => this.log = log;
        public void Render() => log("Render Building");
    }

    public sealed class Lab18Composite : LabPanel
    {
        private readonly Group world = new();
        protected override string Title => "Lab 18 | Composite";

        private void Start()
        {
            var forest = new Group();
            forest.Add(new Tree(Record));
            forest.Add(new Enemy(Record));
            world.Add(new Building(Record));
            world.Add(forest);
            Render();
        }

        protected override void DrawActions()
        {
            if (GUILayout.Button("Render world"))
                Render();
        }

        private void Render()
        {
            Record("World.Render() → Building and Forest group");
            world.Render();
        }
    }
}

