using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Projectile dùng chung cho đạn Player, đạn Enemy và mũi tên Archer.
    /// Layer mask xác định projectile được phép gây damage cho phe nào.
    /// </summary>
    public sealed class Bullet : MonoBehaviour
    {
        static readonly Queue<Bullet> Pool = new Queue<Bullet>();
        Vector2 direction; float speed, expires, nextTrail; int damage, mask; bool hostile, critical;
        SpriteRenderer visual;
        public static Bullet Spawn(Vector2 position, Vector2 direction, float speed, int damage, bool hostile, bool critical = false, bool arrow = false)
        {
            Bullet bullet = null;
            // Object Pooling tái sử dụng projectile đã tắt thay vì Instantiate/Destroy liên tục.
            while (Pool.Count > 0 && bullet == null) bullet = Pool.Dequeue();
            if (!bullet)
            {
                var go = new GameObject("Pooled projectile"); bullet = go.AddComponent<Bullet>();
                bullet.visual = go.AddComponent<SpriteRenderer>();
                bullet.visual.sortingOrder = 50;
                var collider = go.AddComponent<CircleCollider2D>(); collider.radius = .10f; collider.isTrigger = true;
            }
            bullet.visual.sprite = arrow ? DungeonAtlas.Get("arrow", "projectile") : RuntimeSprite.Load("projectile");
            bullet.hostile = hostile; bullet.critical = critical; bullet.damage = damage; bullet.direction = direction.normalized; bullet.speed = speed;
            // Đạn Player chỉ quét Enemy/Wall/Destructible; đạn Enemy chỉ quét Player/Wall/Destructible.
            bullet.mask = LayerMask.GetMask("Wall", hostile ? "Player" : "Enemy", "Destructible");
            bullet.expires = Time.time + 3; bullet.nextTrail = Time.time + .025f;
            bullet.transform.position = position;
            bullet.transform.localScale = Vector3.one * (critical ? 1.35f : 1f);
            bullet.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            bullet.visual.color = arrow ? new Color(1f, .65f, .65f) : hostile ? new Color(1, .28f, .38f) : (critical ? new Color(1f, .88f, .25f) : new Color(.45f, .96f, 1f));
            bullet.gameObject.layer = LayerMask.NameToLayer(hostile ? "EnemyBullet" : "Bullet");
            bullet.gameObject.SetActive(true); return bullet;
        }
        void FixedUpdate()
        {
            // Cập nhật đạn theo nhịp vật lý của Unity.
            if (!GameManager.Instance || !GameManager.Instance.IsPlaying) return;

            // Tính quãng đường đạn đi trong một bước vật lý.
            float step = speed * Time.fixedDeltaTime;
            // Sweep prevents fast projectiles from tunnelling through thin walls.
            // CircleCast sweep giúp đạn nhanh không xuyên qua tường hoặc mục tiêu mỏng.
            // Quét va chạm phía trước để đạn không xuyên qua tường hoặc Enemy.
            RaycastHit2D hit = Physics2D.CircleCast(transform.position, .09f, direction, step, mask);
            if (hit.collider)
            {
                // Đạn Enemy gây damage cho Player.
                if (hostile) hit.collider.GetComponent<PlayerHealth>()?.Damage(damage);

                // Đạn Player gây damage cho Enemy.
                else hit.collider.GetComponent<EnemyHealth>()?.Damage(damage, critical);

                // Nếu trúng thùng phá được thì gây damage cho thùng.
                hit.collider.GetComponent<Breakable>()?.Damage(damage);

                // Tạo hiệu ứng tại vị trí va chạm.
                if (critical || hostile)
                    EffectPool.Shockwave(hit.point, visual.color, critical ? 1.85f : 1.15f, .2f);
                EffectPool.Burst(hit.point, visual.color, critical ? 12 : 6);

                // Đạn đã va chạm nên đưa về Object Pool và dừng xử lý.
                Release(); return;
            }

            // Không va chạm thì tiếp tục di chuyển theo hướng bay.
            transform.position += (Vector3)(direction * step);
            if (Time.time >= nextTrail)
            {
                nextTrail = Time.time + .035f;
                var trailColor = visual.color; trailColor.a = .45f;
                EffectPool.Burst(transform.position, trailColor, 1);
            }
            if (Time.time >= expires) Release();
        }
        void Release() { gameObject.SetActive(false); Pool.Enqueue(this); }
        public static void ClearAll()
        {
            foreach (var b in FindObjectsByType<Bullet>(FindObjectsSortMode.None)) if (b.gameObject.activeSelf) b.Release();
        }
    }
}
