using UnityEngine;

namespace AdaptiveGameMusic
{
    /// <summary>
    /// Zero-code UnityEvent / UI Button / Animation Event bridge for triggering music states,
    /// stingers, mixer profiles, and dialogue ducking directly from the Unity Inspector.
    /// </summary>
    public class AdaptiveMusicEventBridge : MonoBehaviour
    {
        public float crossfadeSeconds = 2.0f;
        public float duckHoldSeconds = 2.5f;
        public AdaptiveMusicStingerCue assignedStinger = null;
        public AdaptiveMusicMixerProfile assignedProfile = null;

        public void TriggerMainMenu() { SwitchTo(GameMusicState.MainMenu); }
        public void TriggerExploration() { SwitchTo(GameMusicState.Exploration); }
        public void TriggerSafeZone() { SwitchTo(GameMusicState.SafeZone); }
        public void TriggerCombat() { SwitchTo(GameMusicState.CombatAction); }
        public void TriggerBoss() { SwitchTo(GameMusicState.BossVictory); }

        public void TriggerDialogueDuck()
        {
            if (AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TriggerDialogueDucking(duckHoldSeconds);
            }
        }

        public void PlayAssignedStinger()
        {
            if (AdaptiveMusicManager.Instance != null && assignedStinger != null)
            {
                AdaptiveMusicManager.Instance.PlayStinger(assignedStinger);
            }
        }

        public void ApplyAssignedProfile()
        {
            if (AdaptiveMusicManager.Instance != null && assignedProfile != null)
            {
                AdaptiveMusicManager.Instance.ApplyProfile(assignedProfile);
            }
        }

        private void SwitchTo(GameMusicState state)
        {
            if (AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TransitionToState(state, crossfadeSeconds);
            }
        }
    }
}
