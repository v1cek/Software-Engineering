using UnityEngine;
using UnityEngine.SceneManagement;

namespace Labs.Singleton
{
    public sealed class Lab10Singleton : LabPanel
    {
        protected override string Title => "Lab 10 | Singleton";

        private void Start()
        {
            Record($"Scene loaded. Score: {Lab10GameManager.Instance.Score}");
            Record($"GameManager ID: {Lab10GameManager.Instance.GetEntityId()}");
            Record($"AudioManager ID: {Lab10AudioManager.Instance.GetEntityId()}");
        }

        protected override void DrawActions()
        {
            if (GUILayout.Button("Add 10 points"))
            {
                Lab10GameManager.Instance.AddScore(10);
                Record($"Score: {Lab10GameManager.Instance.Score}");
            }

            if (GUILayout.Button("Reload scene"))
                SceneManager.LoadScene(gameObject.scene.name);
        }
    }
}


