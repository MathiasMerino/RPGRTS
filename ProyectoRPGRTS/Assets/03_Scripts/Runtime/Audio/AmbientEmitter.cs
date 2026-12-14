using UnityEngine;

namespace Aethernia
{
    // Emisor posicional en bucle (fogata, fragua, taberna). Solo sonido: sin colisiones ni logica.
    public sealed class AmbientEmitter : MonoBehaviour
    {
        public AudioClip Clip; [Range(0, 1)] public float Volume = .5f; [Min(1)] public float Range = 14;
        private AudioSource source;
        private void OnEnable()
        {
            if (Clip == null) return;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.clip = Clip; source.loop = true; source.playOnAwake = false; source.spatialBlend = 1; source.rolloffMode = AudioRolloffMode.Linear; source.minDistance = 1.5f; source.maxDistance = Range;
            var director = AudioDirector.Instance; if (director != null && director.Library != null) source.outputAudioMixerGroup = director.Library.AmbienceGroup;
            ApplyMix(); source.time = Clip.length > 1 ? UnityEngine.Random.Range(0, Clip.length - .5f) : 0; source.Play();
        }
        // The same ambience control also governs positional fire/forge loops.
        // Re-resolve routing when a director appears after this emitter was enabled.
        private void LateUpdate() { ApplyMix(); }
        private void ApplyMix()
        {
            if (source == null) return;
            var director = AudioDirector.Instance;
            var group = director != null && director.Library != null ? director.Library.AmbienceGroup : null;
            if (source.outputAudioMixerGroup != group) source.outputAudioMixerGroup = group;
            var gain = director == null ? 1 : director.State == GameAudioState.MainMenu ? 0 : director.AmbienceGain;
            source.volume = Mathf.Clamp01(Volume) * gain;
        }
        private void OnDisable() { if (source != null) source.Stop(); }
    }
}
