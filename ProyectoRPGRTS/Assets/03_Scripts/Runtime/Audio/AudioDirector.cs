using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Aethernia
{
    public enum GameAudioState { MainMenu, Exploration, Dialogue, RPGCombat, RTSCombat, Dungeon, Victory, Defeat }

    [Serializable] public sealed class AudioZone
    {
        public string Name; public Vector3 Center; [Min(1)] public float Radius = 30;
        public AudioClip Music, Ambience; public bool Dungeon;
        public bool Contains(Vector3 point) { var d = point - Center; d.y = 0; return d.sqrMagnitude <= Radius * Radius; }
    }

    // Unica autoridad de musica y ambiente. Solo lee el estado del juego: nunca cambia turnos, modos ni guardado.
    [DefaultExecutionOrder(-200)]
    public sealed class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }
        [SerializeField] private AudioLibrary library;
        [SerializeField] private DemoFlow flow;
        [SerializeField] private AudioZone[] zones = Array.Empty<AudioZone>();
        private readonly AudioSource[] music = new AudioSource[2], ambience = new AudioSource[2], effects = new AudioSource[4];
        private readonly Dictionary<AudioClip, float> resume = new Dictionary<AudioClip, float>();
        private AudioSource stinger, interfaceVoice;
        private int musicIndex, ambienceIndex, effectIndex;
        private float musicGain = .7f, ambienceGain = .7f, effectsGain = .85f, stingerUntil, stepDistance;
        private float musicRetryAt, ambienceRetryAt;
        private bool stingerWon, subscribed;
        private LostCargoView questView; private WorldExploration world;
        public GameAudioState State { get; private set; }
        public AudioLibrary Library => library;
        public float AmbienceGain => ambienceGain;
        public AudioClip CurrentMusic => music[musicIndex] == null ? null : music[musicIndex].clip;
        public AudioClip CurrentAmbience => ambience[ambienceIndex] == null ? null : ambience[ambienceIndex].clip;
        public int MusicChanges { get; private set; }
        public int StepsPlayed { get; private set; }
        public int ActiveMusicSources { get { var n = 0; foreach (var s in music) if (s != null && s.isPlaying && s.volume > .001f) n++; return n; } }
        public void Configure(AudioLibrary data, DemoFlow owner, AudioZone[] areas) { library = data; flow = owner; zones = areas ?? Array.Empty<AudioZone>(); }
        public void SetGains(float musicVolume, float ambienceVolume, float effectsVolume)
        {
            musicGain = Mathf.Clamp01(musicVolume); ambienceGain = Mathf.Clamp01(ambienceVolume); effectsGain = Mathf.Clamp01(effectsVolume);
            if (stinger != null && library != null) stinger.volume = library.StingerLevel * musicGain;
        }

        private void Awake()
        {
            // Nunca dos directores sonando: el segundo se retira sin crear fuentes.
            if (Instance != null && Instance != this) { enabled = false; Destroy(this); return; }
            Instance = this;
            for (var i = 0; i < 2; i++) { music[i] = Voice("Music " + i, library == null ? null : library.MusicGroup, true); ambience[i] = Voice("Ambience " + i, library == null ? null : library.AmbienceGroup, true); }
            stinger = Voice("Stinger", library == null ? null : library.MusicGroup, false); interfaceVoice = Voice("Interface", library == null ? null : library.UiGroup, false); interfaceVoice.volume = 1;
            for (var i = 0; i < effects.Length; i++) { effects[i] = Voice("Effect " + i, library == null ? null : library.SfxGroup, false); effects[i].spatialBlend = 1; effects[i].minDistance = 3; effects[i].maxDistance = 45; effects[i].rolloffMode = AudioRolloffMode.Linear; }
        }
        private AudioSource Voice(string label, AudioMixerGroup group, bool loop)
        {
            var node = new GameObject(label); node.transform.SetParent(transform, false); var source = node.AddComponent<AudioSource>();
            source.playOnAwake = false; source.loop = loop; source.spatialBlend = 0; source.volume = 0; source.outputAudioMixerGroup = group; source.ignoreListenerPause = loop; return source;
        }
        private void Start()
        {
            questView = FindFirstObjectByType<LostCargoView>(FindObjectsInactive.Include); world = FindFirstObjectByType<WorldExploration>(FindObjectsInactive.Include);
            if (flow != null && flow.Front != null) { SetGains(flow.Front.Preferences.Music, flow.Front.Preferences.Ambience, flow.Front.Preferences.Effects); Route(flow.Front.Audio); }
        }
        // Las voces de combate/interfaz existentes pasan por los mismos grupos del mezclador.
        private void Route(CombatAudioPlayer player)
        {
            if (player == null || library == null || library.SfxGroup == null) return;
            foreach (var source in player.GetComponentsInChildren<AudioSource>(true)) source.outputAudioMixerGroup = source.spatialBlend < .5f ? library.UiGroup : library.SfxGroup;
        }
        private void OnEnable()
        {
            if (flow == null || flow.Director == null || subscribed) return;
            flow.Director.Encounter.Resolved += CombatResolved; flow.Director.Encounter.GroupResolved += CombatResolved; flow.Director.Rts.Resolved += CombatResolved; subscribed = true;
        }
        private void OnDisable()
        {
            if (subscribed && flow != null && flow.Director != null) { flow.Director.Encounter.Resolved -= CombatResolved; flow.Director.Encounter.GroupResolved -= CombatResolved; flow.Director.Rts.Resolved -= CombatResolved; }
            subscribed = false;
            StopStinger();
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
        private AudioClip OutcomeClip(bool won) => library == null ? null : won ? library.Victory : library.Defeat;

        internal bool HandlesOutcome(TurnEncounter encounter, bool won)
            => isActiveAndEnabled && subscribed && stinger != null && flow.Director.Encounter == encounter && Ready(OutcomeClip(won));

        private void StopStinger()
        {
            stingerUntil = 0;
            if (stinger != null) stinger.Stop();
        }

        private void CombatResolved(bool won)
        {
            var clip = OutcomeClip(won);
            if (stinger == null || !Ready(clip)) return;
            stingerWon = won; stingerUntil = Time.unscaledTime + Mathf.Min(clip.length, 7f);
            stinger.Stop(); stinger.clip = clip; stinger.volume = library.StingerLevel * musicGain; stinger.Play();
        }

        public bool Play(AudioClip clip, Vector3 point, float volume = 1)
        {
            if (clip == null || effects[0] == null) return false;
            var source = effects[effectIndex++ % effects.Length]; source.Stop(); source.transform.position = point; source.clip = clip; source.volume = Mathf.Clamp01(volume) * effectsGain; source.Play(); return true;
        }
        public bool PlayInterface(AudioClip clip, float volume = 1)
        { if (clip == null || interfaceVoice == null) return false; interfaceVoice.PlayOneShot(clip, Mathf.Clamp01(volume) * effectsGain); return true; }

        private AudioZone ZoneAt(Vector3 point) { var region=WorldV10.Instance?.AudioAt(point);if(region!=null)return region; foreach (var zone in zones) if (zone != null && zone.Contains(point)) return zone; return null; }
        private GameAudioState Resolve(out AudioZone zone)
        {
            zone = null;
            if (flow == null || flow.Director == null) return GameAudioState.Exploration;
            var session = flow.Session; var mode = session.Mode;
            if (!flow.IsPlaying || mode == PrototypeMode.MainMenu || mode == PrototypeMode.CharacterCreation || mode == PrototypeMode.Intro)
            {
                if (stingerUntil > 0) StopStinger();
                return GameAudioState.MainMenu;
            }
            var encounter = flow.Director.Encounter;
            if (stingerUntil > 0 && (flow.Director.Rts.Active || encounter.GroupActive || encounter.Battle is { Finished: false }))
                StopStinger();
            if (Time.unscaledTime < stingerUntil) return stingerWon ? GameAudioState.Victory : GameAudioState.Defeat;
            if (mode == PrototypeMode.Rts || flow.Director.Rts.Active) return GameAudioState.RTSCombat;
            if (mode == PrototypeMode.TurnCombat) return GameAudioState.RPGCombat;
            if (flow.Director.Hero != null) zone = ZoneAt(flow.Director.Hero.transform.position);
            if (zone != null && zone.Dungeon) return GameAudioState.Dungeon;
            if ((questView != null && questView.DialogueOpen) || (world != null && world.DialogueOpen)) return GameAudioState.Dialogue;
            return GameAudioState.Exploration;
        }
        private void Update()
        {
            if (library == null || music[0] == null) return;
            State = Resolve(out var zone);
            AudioClip track, bed = null; var level = 1f;
            switch (State)
            {
                case GameAudioState.MainMenu: track = library.MainMenu; break;
                case GameAudioState.RPGCombat: track = library.RpgCombat; break;
                case GameAudioState.RTSCombat: track = library.RtsCombat; break;
                case GameAudioState.Dungeon: track = zone != null && zone.Music != null ? zone.Music : library.Dungeon; bed = zone != null && zone.Ambience != null ? zone.Ambience : library.AmbienceDungeon; break;
                case GameAudioState.Victory: case GameAudioState.Defeat: track = CurrentMusic; bed = CurrentAmbience; level = .12f; break;
                default:
                    // Dialogo y paneles conservan la pista: solo se atenua, sin reiniciarla.
                    track = zone != null && zone.Music != null ? zone.Music : library.Exploration; bed = zone != null && zone.Ambience != null ? zone.Ambience : library.AmbienceForest;
                    if (State == GameAudioState.Dialogue) level = .55f; break;
            }
            if (flow != null && flow.Session != null && flow.Session.Paused) level *= .5f;
            Blend(music, ref musicIndex, track, library.MusicLevel * musicGain * level, library.MusicFade, ref musicRetryAt, true);
            Blend(ambience, ref ambienceIndex, bed, library.AmbienceLevel * ambienceGain, library.AmbienceFade, ref ambienceRetryAt, false);
            Footsteps();
        }
        private void Blend(AudioSource[] pair, ref int index, AudioClip wanted, float volume, float seconds, ref float retryAt, bool count)
        {
            // Keep the outgoing voice until the requested clip is ready.
            if (wanted != null && !Ready(wanted)) return;
            if (pair[index].clip != wanted)
            {
                index = 1 - index; var next = pair[index];
                // Keep a voice already fading out when returning quickly to its region.
                if (next.clip != wanted)
                {
                    if (next.clip != null && next.isPlaying) resume[next.clip] = next.time;
                    next.Stop(); next.clip = wanted; next.volume = 0;
                }
                retryAt = 0;
                if (count) MusicChanges++;
            }
            var current = pair[index];
            // Retry only the loaded voice, at most twice a second, from the start if resuming failed.
            if (wanted != null && !current.isPlaying && Time.unscaledTime >= retryAt)
            {
                current.time = retryAt == 0 && resume.TryGetValue(wanted, out var at) && at < wanted.length - .1f ? at : 0;
                current.Play();
                retryAt = Time.unscaledTime + .5f;
            }
            var step = Time.unscaledDeltaTime / Mathf.Max(.1f, seconds);
            for (var i = 0; i < 2; i++)
            {
                var source = pair[i]; var target = i == index && source.clip != null ? volume : 0;
                source.volume = Mathf.MoveTowards(source.volume, target, step * Mathf.Max(.2f, volume));
                if (i != index && source.isPlaying && source.volume <= .0005f) { if (source.clip != null) resume[source.clip] = source.time; source.Stop(); }
            }
        }
        private static bool Ready(AudioClip clip)
        {
            if (clip == null) return false;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            return clip.loadState == AudioDataLoadState.Loaded;
        }
        // Pasos por distancia recorrida: validos para cualquier modelo o clip, sin eventos de animacion.
        private void Footsteps()
        {
            if (flow == null || flow.Director == null || library.Steps.Length == 0 || !flow.IsPlaying) return;
            var hero = flow.Director.Hero; var mode = flow.Session.Mode;
            if (hero == null || !hero.IsMoving || (mode != PrototypeMode.Exploration && mode != PrototypeMode.TurnCombat && mode != PrototypeMode.Rts)) { stepDistance = 0; return; }
            var speed = hero.PresentationVelocity.magnitude; if (speed < .2f) return;
            stepDistance += speed * Time.deltaTime; var stride = speed > 2.2f ? 1.15f : .72f;
            if (stepDistance < stride) return;
            stepDistance = 0; var clip = library.Steps[UnityEngine.Random.Range(0, library.Steps.Length)];
            if (Play(clip, hero.transform.position, library.StepLevel)) StepsPlayed++;
        }
    }
}
