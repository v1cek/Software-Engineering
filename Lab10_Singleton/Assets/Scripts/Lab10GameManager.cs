using UnityEngine;

namespace Labs.Singleton
{
    public sealed class Lab10GameManager : MonoBehaviour
    {
        public static Lab10GameManager Instance { get; private set; }
        public int Score { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void AddScore(int points) => Score += points;

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}

