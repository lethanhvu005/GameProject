using UnityEngine;
namespace DungeonEscape
{
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] int maxHealth = 100;
        [SerializeField] float damageGrace = .65f;
        public int Current { get; private set; }
        public int Maximum => maxHealth;
        float invulnerableUntil;
        PlayerDash dash; ActorVisual visual;
        void Awake() { Current = maxHealth; dash = GetComponent<PlayerDash>(); visual = GetComponent<ActorVisual>(); }
        public void Heal(int value) { Current = Mathf.Min(Current + value, maxHealth); }
        public void UpgradeHealth(int value) { maxHealth += value; Heal(value); }
        public void Damage(int value)
        {
            // Dash và damage grace tạo khoảng miễn sát thương ngắn để người chơi né đòn.
            if (!GameManager.Instance.IsPlaying || Current <= 0 || dash.IsDashing || Time.time < invulnerableUntil) return;
            Current = Mathf.Max(0, Current - value); invulnerableUntil = Time.time + damageGrace;
            GameManager.Instance.Rooms?.NotifyPlayerDamaged();
            visual.Flash(); EffectPool.Burst(transform.position, Color.red, 10);
            UIManager.Instance?.Popup((Vector2)transform.position + Vector2.up * .7f, "-" + value + " Máu", new Color(1f, .35f, .45f), 16);
            AudioManager.Instance.Play("playerhit"); UIManager.Instance.Flash(); CameraFollow.Shake(.2f);
            if (Current == 0) { visual.Die(); GameManager.Instance.Finish(false); } // HP về 0 thì kết thúc run.
        }
    }
}
