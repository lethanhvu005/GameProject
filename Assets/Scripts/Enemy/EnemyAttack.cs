using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Tấn công cận chiến bằng cooldown; Archer dùng EnemyArcher cho đạn tầm xa.
    /// </summary>
    public sealed class EnemyAttack : MonoBehaviour
    {
        public int Damage = 10;
        public float Cooldown = 1;
        float nextAttack;
        public void TryAttack(PlayerHealth target)
        {
            // Tấn công cận chiến được giới hạn bởi cooldown để không gây damage mỗi frame.
            if (Time.time < nextAttack) return;
            nextAttack = Time.time + Cooldown;
            Vector2 dir = (target.transform.position - transform.position).normalized;
            EffectPool.Slash((Vector2)transform.position + dir * .55f, dir, new Color(1f, .35f, .45f), 1.45f);
            target.Damage(Damage);
            GetComponent<ActorVisual>().Attack(dir);
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            if (!GameManager.Instance.IsPlaying || GetComponent<EnemyHealth>().Dead) return;
            var player = collision.collider.GetComponent<PlayerHealth>();
            if (player && !GetComponent<EnemyArcher>()) TryAttack(player);
        }
    }
}
