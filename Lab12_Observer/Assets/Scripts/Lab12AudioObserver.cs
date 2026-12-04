using UnityEngine;

namespace Labs.Observer
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class Lab12AudioObserver : MonoBehaviour
    {
        [SerializeField] private Lab12Player player;
        private AudioSource source;
        private AudioClip hit;

        public void Configure(Lab12Player target) => player = target;

        private void OnEnable()
        {
            source = GetComponent<AudioSource>();
            hit = LabAudio.Tone("Damage", 340, 0.17f);
            player.OnHealthChanged += PlayHit;
        }

        private void OnDisable() => player.OnHealthChanged -= PlayHit;

        private void PlayHit(int health)
        {
            source.PlayOneShot(hit);
            Debug.Log($"Audio observer: hit sound at {health} HP");
        }
    }
}

