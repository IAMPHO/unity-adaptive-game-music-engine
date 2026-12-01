using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace AdaptiveGameMusic
{
    public enum GameMusicState
    {
        MainMenu = 0,
        Exploration = 1,
        SafeZone = 2,
        CombatAction = 3,
        BossVictory = 4
    }

    [Serializable]
    public class AdaptiveTrackEntry
    {
        public string trackTitle = "";
        public int bpm = 120;
        public AudioClip fullMasterClip = null;
        public AudioClip seamlessLoopClip = null;
        public AudioClip shortGameplayLoopClip = null;
        public AudioClip actionStinger60sClip = null;
    }

    [Serializable]
    public class MusicStatePlaylist
    {
        public GameMusicState state = GameMusicState.MainMenu;
        [Range(0f, 1f)] public float defaultVolume = 0.85f;
        public bool playSeamlessLoopByDefault = true;
        public bool shuffleTracks = false;
        public List<AdaptiveTrackEntry> tracks = new List<AdaptiveTrackEntry>();
    }

    [Serializable]
    public class MusicStateChangedEvent : UnityEvent<GameMusicState> {}

    [Serializable]
    public class MusicTrackChangedEvent : UnityEvent<string> {}

    /// <summary>
    /// v1.1.0 Adaptive Game Music Engine featuring Dual-AudioSource Equal-Power Crossfading,
    /// Dedicated Stinger Overlay Channel, Combat Intensity Modulation, BPM Bar-Sync, and Dialogue Ducking.
    /// </summary>
    [DisallowMultipleComponent]
    public class AdaptiveMusicManager : MonoBehaviour
    {
        public static AdaptiveMusicManager Instance { get; private set; }

        [Header("State Playlists")]
        public List<MusicStatePlaylist> playlists = new List<MusicStatePlaylist>();

        [Header("Crossfade & BPM Sync Settings")]
        [Range(0.1f, 8.0f)] public float defaultCrossfadeSeconds = 2.0f;
        public bool quantizeToBarDownbeat = false;
        public int beatsPerBar = 4;
        [Range(0f, 1f)] public float masterMusicVolume = 0.9f;

        [Header("Combat Intensity Modulation (v1.1.0)")]
        [Range(0f, 1f)] public float combatIntensity = 0.75f;
        [Range(0.25f, 1.0f)] public float minIntensityVolumeScale = 0.65f;

        [Header("Dialogue & Stinger Ducking")]
        [Range(0.1f, 1.0f)] public float duckedVolumeMultiplier = 0.32f;
        [Range(0.05f, 2.0f)] public float duckAttackSeconds = 0.25f;
        [Range(0.1f, 3.0f)] public float duckReleaseSeconds = 0.8f;

        [Header("Events (v1.1.0)")]
        public MusicStateChangedEvent onStateChanged = new MusicStateChangedEvent();
        public MusicTrackChangedEvent onTrackChanged = new MusicTrackChangedEvent();

        private AudioSource _sourceA = null;
        private AudioSource _sourceB = null;
        private AudioSource _stingerSource = null;
        private bool _usingSourceA = true;
        private bool _isPaused = false;
        private GameMusicState _currentState = GameMusicState.MainMenu;
        private AdaptiveTrackEntry _currentTrack = null;
        private readonly Dictionary<GameMusicState, int> _playlistIndices = new Dictionary<GameMusicState, int>();
        private Coroutine _crossfadeRoutine = null;
        private Coroutine _duckRoutine = null;
        private Coroutine _stingerRoutine = null;
        private float _currentDuckFactor = 1.0f;
        private float _stateBaseVolume = 0.85f;

        public GameMusicState CurrentState { get { return _currentState; } }
        public AdaptiveTrackEntry CurrentTrack { get { return _currentTrack; } }
        public AudioSource ActiveAudioSource { get { return _usingSourceA ? _sourceA : _sourceB; } }
        public bool IsPlaying { get { return ActiveAudioSource != null && ActiveAudioSource.isPlaying && !_isPaused; } }
        public bool IsPaused { get { return _isPaused; } }
        public float CombatIntensity { get { return combatIntensity; } }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
        }

        private void InitializeAudioSources()
        {
            AudioSource[] existing = GetComponents<AudioSource>();
            _sourceA = existing.Length > 0 ? existing[0] : gameObject.AddComponent<AudioSource>();
            _sourceB = existing.Length > 1 ? existing[1] : gameObject.AddComponent<AudioSource>();
            _stingerSource = existing.Length > 2 ? existing[2] : gameObject.AddComponent<AudioSource>();

            ConfigureMusicSource(_sourceA);
            ConfigureMusicSource(_sourceB);
            ConfigureStingerSource(_stingerSource);
        }

        private static void ConfigureMusicSource(AudioSource src)
        {
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f;
            src.priority = 0;
        }

        private static void ConfigureStingerSource(AudioSource src)
        {
            src.playOnAwake = false;
            src.loop = false;
            src.spatialBlend = 0f;
            src.priority = 1;
        }

        private void Start()
        {
            if (playlists.Count > 0)
            {
                TransitionToState(_currentState, 0.5f);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Smoothly transitions to the target GameMusicState using equal-power crossfading.
        /// </summary>
        public void TransitionToState(GameMusicState targetState, float customCrossfade = -1f)
        {
            MusicStatePlaylist pl = playlists.Find(delegate(MusicStatePlaylist p) { return p.state == targetState; });
            if (pl == null || pl.tracks == null || pl.tracks.Count == 0)
            {
                Debug.LogWarning(string.Format("[AdaptiveMusicManager] No tracks configured for state: {0}", targetState));
                return;
            }

            _currentState = targetState;
            _stateBaseVolume = pl.defaultVolume;
            _isPaused = false;

            int nextIdx = 0;
            int savedIdx;
            if (pl.shuffleTracks && pl.tracks.Count > 1)
            {
                nextIdx = UnityEngine.Random.Range(0, pl.tracks.Count);
            }
            else if (_playlistIndices.TryGetValue(targetState, out savedIdx))
            {
                nextIdx = (savedIdx + 1) % pl.tracks.Count;
            }
            _playlistIndices[targetState] = nextIdx;

            AdaptiveTrackEntry track = pl.tracks[nextIdx];
            AudioClip clipToPlay = pl.playSeamlessLoopByDefault && track.seamlessLoopClip != null
                ? track.seamlessLoopClip
                : (track.fullMasterClip != null ? track.fullMasterClip : track.shortGameplayLoopClip);

            if (clipToPlay == null)
            {
                Debug.LogWarning(string.Format("[AdaptiveMusicManager] Track '{0}' has no assigned AudioClip.", track.trackTitle));
                return;
            }

            int outgoingBpm = (_currentTrack != null && _currentTrack.bpm > 0) ? _currentTrack.bpm : track.bpm;
            _currentTrack = track;
            float fadeDur = customCrossfade >= 0f ? customCrossfade : defaultCrossfadeSeconds;

            if (_crossfadeRoutine != null)
            {
                StopCoroutine(_crossfadeRoutine);
            }
            _crossfadeRoutine = StartCoroutine(CrossfadeToClipRoutine(clipToPlay, pl.playSeamlessLoopByDefault, fadeDur, outgoingBpm));

            if (onStateChanged != null)
            {
                onStateChanged.Invoke(_currentState);
            }
            if (onTrackChanged != null)
            {
                onTrackChanged.Invoke(track.trackTitle);
            }
        }

        /// <summary>
        /// Advances to the next track inside the currently active GameMusicState playlist.
        /// </summary>
        public void PlayNextTrackInCurrentState()
        {
            TransitionToState(_currentState, defaultCrossfadeSeconds);
        }

        /// <summary>
        /// Plays a one-shot stinger cue over the active music track using the dedicated stinger channel.
        /// </summary>
        public void PlayStinger(AdaptiveMusicStingerCue cue)
        {
            if (cue == null || cue.clip == null)
            {
                return;
            }
            if (_stingerRoutine != null)
            {
                StopCoroutine(_stingerRoutine);
            }
            _stingerRoutine = StartCoroutine(PlayStingerRoutine(cue));
        }

        /// <summary>
        /// Plays a raw AudioClip stinger directly on the dedicated overlay channel.
        /// </summary>
        public void PlayStingerClip(AudioClip clip, float volumeScale = 1.0f, bool duckMusic = true)
        {
            if (clip == null || _stingerSource == null)
            {
                return;
            }
            if (duckMusic)
            {
                TriggerDialogueDucking(Mathf.Min(3.5f, Mathf.Max(0.8f, clip.length * 0.35f)));
            }
            _stingerSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale) * masterMusicVolume);
        }

        /// <summary>
        /// Adjusts runtime combat intensity (0..1) to dynamically modulate energy and drive scale.
        /// </summary>
        public void SetCombatIntensity(float intensity)
        {
            combatIntensity = Mathf.Clamp01(intensity);
            ApplyLiveVolume();
        }

        /// <summary>
        /// Updates master volume immediately across active playback sources.
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterMusicVolume = Mathf.Clamp01(volume);
            ApplyLiveVolume();
        }

        /// <summary>
        /// Pauses active music playback cleanly without resetting clip playback position.
        /// </summary>
        public void PauseMusic()
        {
            _isPaused = true;
            if (_sourceA != null && _sourceA.isPlaying) _sourceA.Pause();
            if (_sourceB != null && _sourceB.isPlaying) _sourceB.Pause();
        }

        /// <summary>
        /// Resumes music playback from the exact paused timestamp.
        /// </summary>
        public void ResumeMusic()
        {
            _isPaused = false;
            if (ActiveAudioSource != null)
            {
                ActiveAudioSource.UnPause();
            }
        }

        /// <summary>
        /// Stops all music channels immediately.
        /// </summary>
        public void StopMusic()
        {
            _isPaused = false;
            if (_crossfadeRoutine != null) StopCoroutine(_crossfadeRoutine);
            if (_sourceA != null) _sourceA.Stop();
            if (_sourceB != null) _sourceB.Stop();
        }

        /// <summary>
        /// Applies a ScriptableObject mixer profile preset to this manager at runtime.
        /// </summary>
        public void ApplyProfile(AdaptiveMusicMixerProfile profile)
        {
            if (profile == null) return;
            masterMusicVolume = Mathf.Clamp01(profile.masterMusicVolume);
            defaultCrossfadeSeconds = Mathf.Max(0.1f, profile.defaultCrossfadeSeconds);
            quantizeToBarDownbeat = profile.quantizeToBarDownbeat;
            beatsPerBar = Mathf.Max(1, profile.beatsPerBar);
            duckedVolumeMultiplier = Mathf.Clamp01(profile.duckedVolumeMultiplier);
            duckAttackSeconds = Mathf.Max(0.05f, profile.duckAttackSeconds);
            duckReleaseSeconds = Mathf.Max(0.05f, profile.duckReleaseSeconds);
            ApplyLiveVolume();
        }

        /// <summary>
        /// Temporarily ducks the music volume during voiceover dialogue or critical cinematic SFX.
        /// </summary>
        public void TriggerDialogueDucking(float holdSeconds = 2.5f)
        {
            TriggerCustomDucking(holdSeconds, duckedVolumeMultiplier);
        }

        private void TriggerCustomDucking(float holdSeconds, float targetMultiplier)
        {
            if (_duckRoutine != null)
            {
                StopCoroutine(_duckRoutine);
            }
            _duckRoutine = StartCoroutine(DuckVolumeRoutine(holdSeconds, Mathf.Clamp(targetMultiplier, 0.05f, 1.0f)));
        }

        private float ComputeTargetVolume()
        {
            float intensityScale = (_currentState == GameMusicState.CombatAction || _currentState == GameMusicState.BossVictory)
                ? Mathf.Lerp(minIntensityVolumeScale, 1.0f, combatIntensity)
                : 1.0f;
            return _stateBaseVolume * masterMusicVolume * _currentDuckFactor * intensityScale;
        }

        private IEnumerator PlayStingerRoutine(AdaptiveMusicStingerCue cue)
        {
            if (cue.quantizeToNextBeat && _currentTrack != null && _currentTrack.bpm > 0 && ActiveAudioSource != null && ActiveAudioSource.isPlaying)
            {
                float secPerBeat = 60f / Mathf.Max(60, _currentTrack.bpm);
                float wait = secPerBeat - (ActiveAudioSource.time % secPerBeat);
                if (wait > 0.02f && wait < 1.5f)
                {
                    yield return new WaitForSecondsRealtime(wait);
                }
            }
            if (cue.duckBackgroundMusic)
            {
                TriggerCustomDucking(cue.duckHoldSeconds, cue.musicDuckMultiplier);
            }
            if (_stingerSource != null)
            {
                _stingerSource.PlayOneShot(cue.clip, Mathf.Clamp01(cue.volume) * masterMusicVolume);
            }
        }

        private IEnumerator CrossfadeToClipRoutine(AudioClip nextClip, bool loopClip, float duration, int outgoingBpm)
        {
            if (quantizeToBarDownbeat && outgoingBpm > 0 && ActiveAudioSource != null && ActiveAudioSource.isPlaying)
            {
                float secondsPerBeat = 60f / Mathf.Max(60, outgoingBpm);
                float secondsPerBar = secondsPerBeat * Mathf.Max(1, beatsPerBar);
                float beatWait = secondsPerBar - (ActiveAudioSource.time % secondsPerBar);
                if (beatWait > 0.05f && beatWait < 4.0f)
                {
                    yield return new WaitForSeconds(beatWait);
                }
            }

            AudioSource outgoing = _usingSourceA ? _sourceA : _sourceB;
            AudioSource incoming = _usingSourceA ? _sourceB : _sourceA;
            _usingSourceA = !_usingSourceA;

            incoming.clip = nextClip;
            incoming.loop = loopClip;
            incoming.volume = 0f;
            incoming.Play();

            float startOutVol = outgoing.volume;
            float elapsed = 0f;
            float safeDur = Mathf.Max(0.05f, duration);

            while (elapsed < safeDur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / safeDur);
                float inGain = Mathf.Sin(t * Mathf.PI * 0.5f);
                float outGain = Mathf.Cos(t * Mathf.PI * 0.5f);

                float targetVol = ComputeTargetVolume();
                incoming.volume = targetVol * inGain;
                outgoing.volume = startOutVol * outGain;
                yield return null;
            }

            outgoing.Stop();
            outgoing.volume = 0f;
            incoming.volume = ComputeTargetVolume();
        }

        private IEnumerator DuckVolumeRoutine(float holdSeconds, float targetMultiplier)
        {
            float startFactor = _currentDuckFactor;
            float elapsed = 0f;
            while (elapsed < duckAttackSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                _currentDuckFactor = Mathf.Lerp(startFactor, targetMultiplier, elapsed / Mathf.Max(0.01f, duckAttackSeconds));
                ApplyLiveVolume();
                yield return null;
            }
            _currentDuckFactor = targetMultiplier;
            ApplyLiveVolume();

            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, holdSeconds));

            elapsed = 0f;
            while (elapsed < duckReleaseSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                _currentDuckFactor = Mathf.Lerp(targetMultiplier, 1.0f, elapsed / Mathf.Max(0.01f, duckReleaseSeconds));
                ApplyLiveVolume();
                yield return null;
            }
            _currentDuckFactor = 1.0f;
            ApplyLiveVolume();
        }

        private void ApplyLiveVolume()
        {
            if (ActiveAudioSource != null)
            {
                ActiveAudioSource.volume = ComputeTargetVolume();
            }
        }
    }
}
