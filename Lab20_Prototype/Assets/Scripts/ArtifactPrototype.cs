using System.Collections.Generic;
using UnityEngine;

namespace Labs.Prototype
{
    internal sealed class Artifact
    {
        public Artifact(string name, IEnumerable<string> effects)
        {
            Name = name;
            Effects = new List<string>(effects);
        }

        public string Name { get; set; }
        public List<string> Effects { get; }

        public Artifact Clone() => new Artifact(Name, Effects);
    }

    public sealed class ArtifactPrototype : ScriptableObject
    {
        public string ArtifactName;
        public int Power;
    }
}
