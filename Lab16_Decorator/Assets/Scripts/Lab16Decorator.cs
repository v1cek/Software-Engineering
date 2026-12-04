using UnityEngine;

namespace Labs.Decorator
{
    internal interface IWeapon
    {
        string Hit();
        int Damage { get; }
    }

    internal sealed class BasicWeapon : IWeapon
    {
        public int Damage => 10;
        public string Hit() => "Steel strike";
    }

    internal sealed class FireWeapon : IWeapon
    {
        private readonly IWeapon weapon;
        public FireWeapon(IWeapon weapon) => this.weapon = weapon;
        public int Damage => weapon.Damage + 5;
        public string Hit() => weapon.Hit() + " + burn";
    }

    internal sealed class IceWeapon : IWeapon
    {
        private readonly IWeapon weapon;
        public IceWeapon(IWeapon weapon) => this.weapon = weapon;
        public int Damage => weapon.Damage + 3;
        public string Hit() => weapon.Hit() + " + slow";
    }

    public sealed class Lab16Decorator : LabPanel
    {
        private IWeapon weapon;
        protected override string Title => "Lab 16 | Decorator";

        private void Start()
        {
            weapon = new BasicWeapon();
            Show();
            weapon = new FireWeapon(weapon);
            Show();
            weapon = new IceWeapon(weapon);
            Show();
        }

        protected override void DrawActions()
        {
            if (GUILayout.Button("Add fire"))
            {
                weapon = new FireWeapon(weapon);
                Show();
            }
            if (GUILayout.Button("Add ice"))
            {
                weapon = new IceWeapon(weapon);
                Show();
            }
            if (GUILayout.Button("Reset to base weapon"))
            {
                weapon = new BasicWeapon();
                Show();
            }
        }

        private void Show() => Record($"{weapon.Hit()}: {weapon.Damage} damage");
    }
}

