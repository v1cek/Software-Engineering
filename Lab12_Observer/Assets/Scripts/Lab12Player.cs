using System;
using UnityEngine;

namespace Labs.Observer
{
    public sealed class Lab12Player : MonoBehaviour
    {
        public event Action<int> OnHealthChanged;
        public int Health { get; private set; } = 100;

        public void Damage(int amount)
        {
            int remaining = Mathf.Max(0, Health - amount);
            if (remaining == Health)
                return;

            Health = remaining;
            OnHealthChanged?.Invoke(Health);
        }
    }
}

