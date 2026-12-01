using UnityEngine;

namespace AdaptiveGameMusic
{
    /// <summary>
    /// Scene-level ScriptableObject preset controlling master music volume, crossfade timing,
    /// bar quantization, and voiceover ducking curves.
    /// </summary>
    [CreateAssetMenu(fileName = "NewMusicMixerProfile", menuName = "Adaptive Game Music/Mixer Profile", order = 11)]
    public class AdaptiveMusicMixerProfile : ScriptableObject
    {
        public string profileName = "Default Gameplay Profile";
        [Range(0f, 1f)] public float masterMusicVolume = 0.9f;
        [Range(0.1f, 8.0f)] public float defaultCrossfadeSeconds = 2.0f;
        public bool quantizeToBarDownbeat = false;
        [Range(1, 12)] public int beatsPerBar = 4;
        [Range(0.1f, 1.0f)] public float duckedVolumeMultiplier = 0.32f;
        [Range(0.05f, 2.0f)] public float duckAttackSeconds = 0.25f;
        [Range(0.1f, 3.0f)] public float duckReleaseSeconds = 0.8f;
    }
}
