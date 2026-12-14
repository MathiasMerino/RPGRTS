using System;
using UnityEngine;

namespace Aethernia
{
    [Serializable]
    public sealed class DemoPreferences
    {
        public float Master = .8f;
        public float Effects = .85f;
        // PRODUCTION 2.0: aditivos; una preferencia antigua sin estos campos conserva los valores por defecto.
        public float Music = .7f, Ambience = .7f;
        public float CameraSpeed = 12;
        public int Width = 1920, Height = 1080, Quality = 1;
        public bool Fullscreen;
        private const string Key = "Aethernia.Demo.Options.v1";
        internal static string SessionStorageKey;
        [NonSerialized] public string StorageKey=Key;
        public static DemoPreferences Load(string storageKey=null)
        {
            storageKey=storageKey??SessionStorageKey??Key;
            DemoPreferences p;
            try { p = JsonUtility.FromJson<DemoPreferences>(PlayerPrefs.GetString(storageKey, "")); }
            catch (ArgumentException) { p = null; }
            if (p == null) p = new DemoPreferences();
            p.StorageKey=storageKey;
            p.Master = Safe(p.Master, 0, 1, .8f); p.Effects = Safe(p.Effects, 0, 1, .85f); p.Music = Safe(p.Music, 0, 1, .7f); p.Ambience = Safe(p.Ambience, 0, 1, .7f);
            p.CameraSpeed = Safe(p.CameraSpeed, 4, 24, 12);
            if (p.Width < 800 || p.Width > 7680 || p.Height < 600 || p.Height > 4320) { p.Width = 1920; p.Height = 1080; }
            p.Quality = Mathf.Clamp(p.Quality, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            return p;
        }
        private static float Safe(float x, float min, float max, float fallback) => float.IsNaN(x) || float.IsInfinity(x) ? fallback : Mathf.Clamp(x, min, max);
        public void Apply(CombatAudioPlayer audio, IsometricCameraRig camera, bool display)
        {
            AudioListener.volume = Master;
            if (audio != null) audio.EffectsGain = Effects;
            if (AudioDirector.Instance != null) AudioDirector.Instance.SetGains(Music, Ambience, Effects);
            if (camera != null) camera.SetPanSpeed(CameraSpeed);
            QualitySettings.SetQualityLevel(Quality, true);
            if (display && !Application.isEditor) Screen.SetResolution(Width, Height, Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }
        public void Save() { PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(this)); PlayerPrefs.Save(); }
    }
}
