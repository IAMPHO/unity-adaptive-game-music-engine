using UnityEngine;

namespace AdaptiveGameMusic
{
    /// <summary>
    /// Drop-in 2D/3D Trigger Zone component that automatically transitions the AdaptiveMusicManager
    /// when a player enters or exits a region (e.g., Boss Arena, Safe Town, Exploration Biome).
    /// </summary>
    public class AdaptiveMusicTriggerZone : MonoBehaviour
    {
        public string requiredPlayerTag = "Player";
        public GameMusicState enterMusicState = GameMusicState.CombatAction;
        public bool revertOnExit = true;
        public GameMusicState exitMusicState = GameMusicState.Exploration;
        [Range(0.2f, 6.0f)] public float crossfadeSeconds = 2.0f;
        public Color gizmoColor = new Color(0.0f, 0.85f, 1.0f, 0.35f);

        private void OnTriggerEnter(Collider other)
        {
            if (IsMatchingTrigger(other.gameObject) && AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TransitionToState(enterMusicState, crossfadeSeconds);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (revertOnExit && IsMatchingTrigger(other.gameObject) && AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TransitionToState(exitMusicState, crossfadeSeconds);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsMatchingTrigger(other.gameObject) && AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TransitionToState(enterMusicState, crossfadeSeconds);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (revertOnExit && IsMatchingTrigger(other.gameObject) && AdaptiveMusicManager.Instance != null)
            {
                AdaptiveMusicManager.Instance.TransitionToState(exitMusicState, crossfadeSeconds);
            }
        }

        private bool IsMatchingTrigger(GameObject obj)
        {
            return string.IsNullOrEmpty(requiredPlayerTag) || obj.CompareTag(requiredPlayerTag);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = gizmoColor;
            BoxCollider box = GetComponent<BoxCollider>();
            if (box != null)
            {
                Gizmos.DrawWireCube(transform.position + box.center, box.size);
            }
            else
            {
                Gizmos.DrawWireSphere(transform.position, 2.0f);
            }
        }
    }
}
