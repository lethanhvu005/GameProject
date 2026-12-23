using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Archer bắn projectile theo hướng Player, với AI quyết định lúc nào giữ khoảng cách.
    /// </summary>
    public sealed class EnemyArcher : MonoBehaviour
    {
        public int Damage = 15;
        public float FireInterval = 1.5f, ProjectileSpeed = 8;
        float nextFire;
        void Start() { nextFire = Time.time + 1; }
        public void TryFire(Vector2 direction)
        {
            // Archer bắn projectile tầm xa theo hướng Player với fire rate riêng.
            if (Time.time < nextFire) return;
            nextFire = Time.time + FireInterval;
            Bullet.Spawn((Vector2)transform.position + direction * .65f, direction, ProjectileSpeed, Damage, true, arrow: true);
            GetComponent<ActorVisual>().Attack(direction);
        }
    }
}
