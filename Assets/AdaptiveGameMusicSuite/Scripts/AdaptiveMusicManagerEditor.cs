#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace AdaptiveGameMusic.EditorTools
{
    [CustomEditor(typeof(AdaptiveMusicManager))]
    public class AdaptiveMusicManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            AdaptiveMusicManager mgr = (AdaptiveMusicManager)target;
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Adaptive Music Engine v1.1.0 — Live Controls", EditorStyles.boldLabel);

            string clipLabel = (mgr.CurrentTrack != null) ? mgr.CurrentTrack.trackTitle : "Not Playing";
            EditorGUILayout.LabelField("Active State / Track", string.Format("{0} | {1}", mgr.CurrentState, clipLabel));

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Main Menu")) mgr.TransitionToState(GameMusicState.MainMenu);
                if (GUILayout.Button("Exploration")) mgr.TransitionToState(GameMusicState.Exploration);
                if (GUILayout.Button("Safe Zone")) mgr.TransitionToState(GameMusicState.SafeZone);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Combat Action")) mgr.TransitionToState(GameMusicState.CombatAction);
                if (GUILayout.Button("Boss / Victory")) mgr.TransitionToState(GameMusicState.BossVictory);
                if (GUILayout.Button("Duck Dialogue")) mgr.TriggerDialogueDucking(2.5f);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Next Track")) mgr.PlayNextTrackInCurrentState();
                if (GUILayout.Button("Test Stinger"))
                {
                    AudioClip stClip = mgr.CurrentTrack != null ? mgr.CurrentTrack.actionStinger60sClip : null;
                    if (stClip != null) mgr.PlayStingerClip(stClip, 1.0f, true);
                }
                if (GUILayout.Button(mgr.IsPaused ? "Resume" : "Pause"))
                {
                    if (mgr.IsPaused) mgr.ResumeMusic(); else mgr.PauseMusic();
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        [MenuItem("Tools/Adaptive Game Music/Create Manager Rig")]
        public static void CreateManagerRig()
        {
            GameObject go = new GameObject("AdaptiveMusicManager");
            go.AddComponent<AdaptiveMusicManager>();
            go.AddComponent<AdaptiveMusicDemoUI>();
            Undo.RegisterCreatedObjectUndo(go, "Create AdaptiveMusicManager");
            Selection.activeGameObject = go;
        }
    }
}
#endif
