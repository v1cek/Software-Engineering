using System;
using UnityEngine;

namespace Labs.Facade
{
    internal sealed class AudioSystem
    {
        private readonly AudioSource source;
        private readonly Action<string> log;

        public AudioSystem(AudioSource source, Action<string> log)
        {
            this.source = source;
            this.log = log;
        }

        public void Start()
        {
            source.clip = LabAudio.Tone("Session", 260, 0.75f);
            source.Play();
            log("AudioSystem: played session theme");
        }

        public void Stop()
        {
            source.Stop();
            log("AudioSystem: stopped");
        }
    }

    internal sealed class SaveSystem
    {
        private const string Key = "CSharpLabs.Lab19.Checkpoint";
        private readonly Action<string> log;
        public SaveSystem(Action<string> log) => this.log = log;

        public void Load() => log($"SaveSystem: checkpoint {PlayerPrefs.GetInt(Key, 0)}");

        public void Save()
        {
            int next = PlayerPrefs.GetInt(Key, 0) + 1;
            PlayerPrefs.SetInt(Key, next);
            PlayerPrefs.Save();
            log($"SaveSystem: saved checkpoint {next}");
        }
    }

    internal sealed class UISystem
    {
        private readonly Action<string> log;
        public UISystem(Action<string> log) => this.log = log;
        public void Show(string screen) => log($"UISystem: showing {screen}");
    }

    internal sealed class GameFacade
    {
        private readonly AudioSystem audio;
        private readonly SaveSystem save;
        private readonly UISystem ui;

        public GameFacade(AudioSource source, Action<string> log)
        {
            audio = new AudioSystem(source, log);
            save = new SaveSystem(log);
            ui = new UISystem(log);
        }

        public void StartGame()
        {
            save.Load();
            audio.Start();
            ui.Show("HUD");
        }

        public void EndGame()
        {
            save.Save();
            audio.Stop();
            ui.Show("menu");
        }
    }

    internal sealed class GameController
    {
        private readonly GameFacade game;
        public GameController(GameFacade game) => this.game = game;
        public void Start() => game.StartGame();
        public void End() => game.EndGame();
    }

    [RequireComponent(typeof(AudioSource))]
    public sealed class Lab19Facade : LabPanel
    {
        private GameController controller;
        protected override string Title => "Lab 19 | Facade";
        private void Start() => controller = new GameController(new GameFacade(GetComponent<AudioSource>(), Record));

        protected override void DrawActions()
        {
            if (GUILayout.Button("Start game"))
                controller.Start();
            if (GUILayout.Button("Save and return to menu"))
                controller.End();
        }
    }
}

