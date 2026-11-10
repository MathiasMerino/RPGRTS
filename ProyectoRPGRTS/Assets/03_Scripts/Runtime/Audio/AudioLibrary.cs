using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Aethernia
{
    [CreateAssetMenu(menuName = "Aethernia/Audio library")]
    public sealed class AudioLibrary : ScriptableObject
    {
        [Header("Musica por estado")] public AudioClip MainMenu; public AudioClip Exploration, Village, Dungeon, RpgCombat, RtsCombat, Tavern, Mystery;
        [Header("Cierres")] public AudioClip Victory; public AudioClip Defeat;
        [Header("Ambientes")] public AudioClip AmbienceVillage; public AudioClip AmbienceForest, AmbienceDungeon, AmbienceFire;
        [Header("Efectos")] public AudioClip[] Steps = Array.Empty<AudioClip>(); public AudioClip Door, Anvil, Order, Notify, Build, UnitMove;
        [Header("Mezclador")] public AudioMixer Mixer; public AudioMixerGroup MusicGroup, AmbienceGroup, SfxGroup, UiGroup;
        [Range(0, 1)] public float MusicLevel = .55f, AmbienceLevel = .5f, StepLevel = .35f, StingerLevel = .7f;
        [Min(.1f)] public float MusicFade = 1.6f, AmbienceFade = 2.5f;
    }
}
