using UnityEngine;

namespace AdaptiveGameMusic
{
    /// <summary>
    /// v1.1.0 interactive Play-Mode audition dashboard for testing all 5 Game Music States,
    /// Stinger Overlay Cues, Combat Intensity Scaling, Pause/Resume, and Dialogue Ducking.
    /// </summary>
    public class AdaptiveMusicDemoUI : MonoBehaviour
    {
        public bool showRuntimeDashboard = true;

        private void OnGUI()
        {
            if (!showRuntimeDashboard || AdaptiveMusicManager.Instance == null)
            {
                return;
            }

            AdaptiveMusicManager mgr = AdaptiveMusicManager.Instance;
            GUI.Box(new Rect(20, 20, 470, 385), "Adaptive Game Music Engine v1.1.0 — Audition HUD");

            string activeTitle = mgr.CurrentTrack != null ? mgr.CurrentTrack.trackTitle : "None";
            int activeBpm = mgr.CurrentTrack != null ? mgr.CurrentTrack.bpm : 0;

            GUI.Label(new Rect(36, 52, 430, 24), string.Format("State: {0}  |  Paused: {1}", mgr.CurrentState, mgr.IsPaused));
            GUI.Label(new Rect(36, 76, 430, 24), string.Format("Active Track: {0} ({1} BPM)", activeTitle, activeBpm));

            GUI.Label(new Rect(36, 108, 180, 22), "Switch Game State:");
            if (GUI.Button(new Rect(36, 134, 136, 30), "Main Menu"))
                mgr.TransitionToState(GameMusicState.MainMenu);
            if (GUI.Button(new Rect(182, 134, 136, 30), "Exploration"))
                mgr.TransitionToState(GameMusicState.Exploration);
            if (GUI.Button(new Rect(328, 134, 140, 30), "Safe Zone"))
                mgr.TransitionToState(GameMusicState.SafeZone);

            if (GUI.Button(new Rect(36, 172, 210, 30), "Combat / Cyberpunk Action"))
                mgr.TransitionToState(GameMusicState.CombatAction);
            if (GUI.Button(new Rect(258, 172, 210, 30), "Boss / Orchestral Climax"))
                mgr.TransitionToState(GameMusicState.BossVictory);

            if (GUI.Button(new Rect(36, 214, 136, 30), "Next Track"))
                mgr.PlayNextTrackInCurrentState();
            if (GUI.Button(new Rect(182, 214, 136, 30), "Duck Dialogue"))
                mgr.TriggerDialogueDucking(2.5f);
            if (GUI.Button(new Rect(328, 214, 140, 30), "15s Stinger Test"))
            {
                AudioClip stClip = mgr.CurrentTrack != null ? mgr.CurrentTrack.actionStinger60sClip : null;
                if (stClip != null) mgr.PlayStingerClip(stClip, 1.0f, true);
            }

            if (GUI.Button(new Rect(36, 254, 210, 28), mgr.IsPaused ? "Resume Music" : "Pause Music"))
            {
                if (mgr.IsPaused) mgr.ResumeMusic();
                else mgr.PauseMusic();
            }
            if (GUI.Button(new Rect(258, 254, 210, 28), "Restart Current State"))
            {
                mgr.TransitionToState(mgr.CurrentState, 0.8f);
            }

            GUI.Label(new Rect(36, 298, 165, 22), string.Format("Combat Intensity: {0:0.00}", mgr.CombatIntensity));
            float newInt = GUI.HorizontalSlider(new Rect(205, 304, 260, 20), mgr.CombatIntensity, 0f, 1f);
            if (!Mathf.Approximately(newInt, mgr.CombatIntensity))
            {
                mgr.SetCombatIntensity(newInt);
            }

            GUI.Label(new Rect(36, 336, 165, 22), string.Format("Master Volume: {0:0.00}", mgr.masterMusicVolume));
            float newVol = GUI.HorizontalSlider(new Rect(205, 342, 260, 20), mgr.masterMusicVolume, 0f, 1f);
            if (!Mathf.Approximately(newVol, mgr.masterMusicVolume))
            {
                mgr.SetMasterVolume(newVol);
            }
        }
    }
}
