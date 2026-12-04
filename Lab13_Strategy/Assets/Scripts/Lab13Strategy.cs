using UnityEngine;

namespace Labs.Strategy
{
    internal interface IAttackStrategy
    {
        string Attack();
    }

    internal sealed class MeleeAttack : IAttackStrategy
    {
        public string Attack() => "Sword strike: 18 damage";
    }

    internal sealed class RangedAttack : IAttackStrategy
    {
        public string Attack() => "Arrow shot: 12 damage";
    }

    internal sealed class MagicAttack : IAttackStrategy
    {
        public string Attack() => "Arcane bolt: 24 damage";
    }

    internal sealed class FrostAttack : IAttackStrategy
    {
        public string Attack() => "Frost burst: 14 damage and slow";
    }

    internal sealed class Player
    {
        public IAttackStrategy Strategy { private get; set; } = new MeleeAttack();
        public string Attack() => Strategy.Attack();
    }

    public sealed class Lab13Strategy : LabPanel
    {
        private readonly Player player = new();
        protected override string Title => "Lab 13 | Strategy";

        protected override void DrawActions()
        {
            if (GUILayout.Button("Melee (1)") || Pressed(KeyCode.Alpha1))
                AttackWith(new MeleeAttack());

            if (GUILayout.Button("Ranged (2)") || Pressed(KeyCode.Alpha2))
                AttackWith(new RangedAttack());

            if (GUILayout.Button("Magic (3)") || Pressed(KeyCode.Alpha3))
                AttackWith(new MagicAttack());

            if (GUILayout.Button("Frost (4)") || Pressed(KeyCode.Alpha4))
                AttackWith(new FrostAttack());
        }

        private void AttackWith(IAttackStrategy strategy)
        {
            player.Strategy = strategy;
            Record(player.Attack());
        }
    }
}

