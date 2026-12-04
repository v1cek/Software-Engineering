using UnityEngine;

namespace Labs.Singleton
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class Lab10AudioManager : MonoBehaviour
    {
        public static Lab10AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            AudioSource source = GetComponent<AudioSource>();
            source.clip = LabAudio.Tone("Background tone", 196, 2);
            source.loop = true;
            source.volume = 0.35f;
            source.Play();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}

