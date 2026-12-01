using UnityEngine;

namespace AdaptiveGameMusic
{
    /// <summary>
    /// Reusable ScriptableObject configuration for one-shot victory, alert, boss-intro,
    /// or UI stinger cues that play cleanly over the active soundtrack.
    /// </summary>
    [CreateAssetMenu(fileName = "NewMusicStingerCue", menuName = "Adaptive Game Music/Stinger Cue", order = 10)]
    public class AdaptiveMusicStingerCue : ScriptableObject
    {
        public string stingerName = "Victory Fanfare";
        public AudioClip clip = null;
        [Range(0.05f, 1.5f)] public float volume = 1.0f;
        public bool duckBackgroundMusic = true;
        [Range(0.1f, 1.0f)] public float musicDuckMultiplier = 0.35f;
        [Range(0.2f, 8.0f)] public float duckHoldSeconds = 2.0f;
        public bool quantizeToNextBeat = false;
    }
}
