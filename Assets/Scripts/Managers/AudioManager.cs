using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Cache AudioClip trong Resources, phát SFX bằng effects AudioSource và đổi nhạc
    /// dungeon/Boss bằng music AudioSource loop.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        AudioSource music, effects; readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        void Awake()
        {
            Instance = this; music = gameObject.AddComponent<AudioSource>(); effects = gameObject.AddComponent<AudioSource>();
            music.loop = true; music.volume = .25f; effects.volume = .55f;
            AudioListener.volume = SaveManager.Volume;
            foreach (string name in new[] { "gun", "reload", "hit", "death", "playerhit", "coin", "pickup", "chest", "door", "boss", "dash", "victory", "gameover" })
                clips[name] = Resources.Load<AudioClip>("Audio/" + name);
        }
        public void Play(string name) { if (clips.TryGetValue(name, out var clip) && clip) effects.PlayOneShot(clip); }
        public void SetBoss(bool boss)
        {
            // Đổi nhạc nền dungeon/Boss theo room hiện tại; AudioClip được cache từ Resources.
            var clip = Resources.Load<AudioClip>("Audio/" + (boss ? "boss_music" : "dungeon_music"));
            if (music.clip == clip) return; music.clip = clip; music.Play();
        }
    }
}
