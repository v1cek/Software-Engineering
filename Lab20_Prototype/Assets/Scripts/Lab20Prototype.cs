using UnityEngine;

namespace Labs.Prototype
{
    internal sealed class EnemyPrototype
    {
        public string Name { get; set; }
        public int Health { get; set; }

        public EnemyPrototype(string name, int health)
        {
            Name = name;
            Health = health;
        }

        public EnemyPrototype Clone() => new EnemyPrototype(Name, Health);
    }

    public sealed class Lab20Prototype : LabPanel
    {
        [SerializeField] private GameObject prototype;
        private readonly EnemyPrototype template = new("Sentinel", 80);
        private int count;

        protected override string Title => "Lab 20 | Prototype";

        public void Configure(GameObject source) => prototype = source;
        private void Start() => CreateClone();

        protected override void DrawActions()
        {
            if (GUILayout.Button("Clone and customize"))
                CreateClone();
            if (GUILayout.Button("Compare artifact clones"))
                CompareArtifacts();
        }

        private void CompareArtifacts()
        {
            Artifact[] originals =
            {
                new Artifact("Sword", new[] { "Slash" }),
                new Artifact("Shield", new[] { "Block" }),
                new Artifact("Potion", new[] { "Heal" })
            };
            foreach (Artifact original in originals)
            {
                Artifact clone = original.Clone();
                clone.Name += " copy";
                clone.Effects.Add("Rare");
                Record($"{original.Name}: {original.Effects.Count} effect; {clone.Name}: {clone.Effects.Count}");
            }

            ArtifactPrototype prototype = ScriptableObject.CreateInstance<ArtifactPrototype>();
            prototype.ArtifactName = "Sword";
            prototype.Power = 20;
            ArtifactPrototype copy = Instantiate(prototype);
            copy.Power += 5;
            Record($"{prototype.ArtifactName}: ScriptableObject power {prototype.Power}; copy {copy.Power}");
            Destroy(copy);
            Destroy(prototype);
        }

        private void CreateClone()
        {
            if (count >= 6)
            {
                Record("Six clone positions are occupied.");
                return;
            }

            EnemyPrototype model = template.Clone();
            model.Name += $" clone {count + 1}";
            model.Health -= 10 * (count + 1);
            Vector3 position = new Vector3(-1.2f + count % 3 * 1.4f, 0.7f, count / 3 * 1.55f);
            GameObject copy = Instantiate(prototype, position, Quaternion.identity);
            copy.name = model.Name;
            copy.transform.localScale = new Vector3(0.65f, 0.8f + count * 0.16f, 0.65f);
            copy.GetComponent<Renderer>().material.color = Color.HSVToRGB(0.43f + count * 0.07f, 0.62f, 0.9f);
            count++;
            Record($"{model.Name}: {model.Health} HP; original: {template.Health} HP");
        }
    }
}
