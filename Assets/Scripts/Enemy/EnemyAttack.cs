using UnityEngine;
namespace DungeonEscape
{
    public sealed class EnemyAttack : MonoBehaviour
    {
        public int Damage = 10;
        public float Cooldown = 1;
        float nextAttack;
        public void TryAttack(PlayerHealth target)
        {
            if (Time.time < nextAttack) return;
            nextAttack = Time.time + Cooldown; target.Damage(Damage);
            GetComponent<ActorVisual>().Attack();
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            if (!GameManager.Instance.IsPlaying || GetComponent<EnemyHealth>().Dead) return;
            var player = collision.collider.GetComponent<PlayerHealth>();
            if (player && !GetComponent<EnemyArcher>()) TryAttack(player);
        }
    }
}
