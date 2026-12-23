using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Trung tâm xử lý HP của Player. Quái, đạn và Boss đều gọi Damage/Heal,
    /// không sửa Current trực tiếp để giữ chung luật miễn sát thương và Game Over.
    /// </summary>
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] int maxHealth = 100; // Máu tối đa.
        [SerializeField] float damageGrace = .65f; // Thời gian miễn sát thương.
        public int Current { get; private set; } // Máu hiện tại.
        public int Maximum => maxHealth; // Lấy máu tối đa.
        float invulnerableUntil;
        PlayerDash dash;
        ActorVisual visual;

        void Awake()
        {
            Current = maxHealth; // Bắt đầu với đầy máu.
            dash = GetComponent<PlayerDash>();
            visual = GetComponent<ActorVisual>();
        }

        public void Heal(int value)
        {
            // Hồi máu nhưng không vượt quá giới hạn.
            Current = Mathf.Min(
                Current + value,
                maxHealth
            );
        }

        public void UpgradeHealth(int value)
        {
            maxHealth += value; // Tăng giới hạn máu.
            Heal(value);
        }
        public void Damage(int value)
        {
            // Dash và damage grace tạo khoảng miễn sát thương ngắn để người chơi né đòn.
            // IsPlaying ngăn damage tiếp tục sau Victory/Game Over.
            if (
                !GameManager.Instance.IsPlaying ||
                Current <= 0 ||
                dash.IsDashing ||
                Time.time < invulnerableUntil
            )
            {
                return;
            }

            // Trừ sát thương và không cho máu âm.
            Current = Mathf.Max(
                0,
                Current - value
            );

            invulnerableUntil =
                Time.time + damageGrace;

            GameManager.Instance.Rooms?
                .NotifyPlayerDamaged();

            visual.Flash(); // Player chớp sáng khi bị đánh.

            EffectPool.Burst(
                transform.position,
                Color.red,
                10
            );

            UIManager.Instance?.Popup(
                (Vector2)transform.position + Vector2.up * .7f,
                "-" + value + " Máu",
                new Color(1f, .35f, .45f),
                16
            );

            AudioManager.Instance.Play("playerhit"); // Phát âm thanh bị đánh.
            UIManager.Instance.Flash();
            CameraFollow.Shake(.2f);
            if (Current == 0)
            {
                // GameManager khóa gameplay và mở màn hình Game Over khi HP về 0.
                visual.Die(); // Chạy animation chết.
                GameManager.Instance.Finish(false); // Chuyển sang Game Over.
            }
        }
    }
}
