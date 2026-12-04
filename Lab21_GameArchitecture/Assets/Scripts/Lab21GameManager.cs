using System;
using UnityEngine;

namespace Labs.Architecture
{
    public sealed class Lab21GameManager : MonoBehaviour
    {
        public static Lab21GameManager Instance { get; private set; }
        public event Action<string> Changed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Publish(string message) => Changed?.Invoke(message);
    }
}

