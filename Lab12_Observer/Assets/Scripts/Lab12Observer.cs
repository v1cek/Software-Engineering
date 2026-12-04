using System;
using System.Diagnostics;
using UnityEngine;

namespace Labs.Observer
{
    public sealed class Lab12Observer : LabPanel
    {
        [SerializeField] private Lab12Player player;
        private int displayedHealth;

        protected override string Title => "Lab 12 | Observer";

        public void Configure(Lab12Player target) => player = target;

        private void OnEnable()
        {
            displayedHealth = player.Health;
            player.OnHealthChanged += UpdateHealth;
        }

        private void OnDisable() => player.OnHealthChanged -= UpdateHealth;

        private void UpdateHealth(int health)
        {
            displayedHealth = health;
            Record($"HealthUI received OnHealthChanged: {health} HP");
        }

        protected override void DrawActions()
        {
            GUILayout.Label($"Player HP: {displayedHealth}");
            if (GUILayout.Button("Take 15 damage (H)") || Pressed(KeyCode.H))
                player.Damage(15);

            if (GUILayout.Button("Compare direct and event dispatch"))
            {
                const int iterations = 100000;
                var probe = new DispatchProbe();
                long direct = Measure(probe, false, iterations);
                long throughEvent = Measure(probe, true, iterations);
                Record($"{iterations:N0} calls: direct {direct} ticks, event {throughEvent} ticks");
            }
        }

        private static long Measure(DispatchProbe probe, bool throughEvent, int iterations)
        {
            probe.Direct();
            probe.Publish();
            long start = Stopwatch.GetTimestamp();
            if (throughEvent)
            {
                for (int i = 0; i < iterations; i++)
                    probe.Publish();
            }
            else
            {
                for (int i = 0; i < iterations; i++)
                    probe.Direct();
            }
            return Stopwatch.GetTimestamp() - start;
        }

        private sealed class DispatchProbe
        {
            private event Action Changed;
            private int total;

            public DispatchProbe() => Changed += Direct;
            public void Direct() => total++;
            public void Publish() => Changed?.Invoke();
        }
    }
}

