using System.Collections.Generic;
using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Quản lý viên đạn dùng chung cho người chơi, quái vật và cung thủ.
    /// Mỗi viên đạn biết hướng bay, tốc độ, sát thương và phe sở hữu.
    /// </summary>
    public sealed class Bullet : MonoBehaviour
    {
        // Danh sách viên đạn đã tắt để tái sử dụng, tránh tạo/xóa quá nhiều object.
        static readonly Queue<Bullet> Pool = new Queue<Bullet>();
        Vector2 direction;
        float speed;
        float expires;
        float nextTrail;
        int damage;
        int mask;
        bool hostile;
        bool critical;
        SpriteRenderer visual;
        public static Bullet Spawn(Vector2 position, Vector2 direction, float speed, int damage, bool hostile, bool critical = false, bool arrow = false)
        {
            Bullet bullet = null;
            // Lấy một viên đạn cũ từ danh sách nếu có thể tái sử dụng.
            while (Pool.Count > 0 && bullet == null) bullet = Pool.Dequeue();
            if (!bullet)
            {
                // Nếu chưa có viên đạn cũ, tạo viên đạn mới và gắn hình ảnh + vùng va chạm.
                var go = new GameObject("Pooled projectile");
                bullet = go.AddComponent<Bullet>();
                bullet.visual = go.AddComponent<SpriteRenderer>();
                bullet.visual.sortingOrder = 50;
                var collider = go.AddComponent<CircleCollider2D>();
                collider.radius = .10f;
                collider.isTrigger = true;
            }
            // Gán hình ảnh theo loại đạn.
            bullet.visual.sprite = arrow ? DungeonAtlas.Get("arrow", "projectile") : RuntimeSprite.Load("projectile");
            bullet.hostile = hostile; bullet.critical = critical; bullet.damage = damage; bullet.direction = direction.normalized; bullet.speed = speed;
            // Chọn lớp va chạm: đạn người chơi trúng quái, đạn quái trúng người chơi.
            bullet.mask = LayerMask.GetMask("Wall", hostile ? "Player" : "Enemy", "Destructible");
            // Đạn tồn tại tối đa 3 giây và bắt đầu tạo vệt sau một khoảng ngắn.
            bullet.expires = Time.time + 3;
            bullet.nextTrail = Time.time + .025f;
            bullet.transform.position = position;
            bullet.transform.localScale = Vector3.one * (critical ? 1.35f : 1f);
            bullet.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            bullet.visual.color = arrow ? new Color(1f, .65f, .65f) : hostile ? new Color(1, .28f, .38f) : (critical ? new Color(1f, .88f, .25f) : new Color(.45f, .96f, 1f));
            bullet.gameObject.layer = LayerMask.NameToLayer(hostile ? "EnemyBullet" : "Bullet");
            // Bật viên đạn và trả về cho nơi gọi.
            bullet.gameObject.SetActive(true);
            return bullet;
        }
        void FixedUpdate()
        {
            // Cập nhật đạn theo nhịp vật lý của Unity.
            if (!GameManager.Instance || !GameManager.Instance.IsPlaying) return;

            // Tính quãng đường đạn đi trong một bước vật lý.
            float step = speed * Time.fixedDeltaTime;
            // Quét một vùng hình tròn phía trước để đạn nhanh không xuyên qua tường hoặc quái vật.
            RaycastHit2D hit = Physics2D.CircleCast(transform.position, .09f, direction, step, mask);
            if (hit.collider)
            {
                // Nếu là đạn quái, gây sát thương cho người chơi.
                if (hostile) hit.collider.GetComponent<PlayerHealth>()?.Damage(damage);

                // Nếu là đạn người chơi, gây sát thương cho quái vật.
                else hit.collider.GetComponent<EnemyHealth>()?.Damage(damage, critical);

                // Nếu trúng thùng phá được thì gây damage cho thùng.
                hit.collider.GetComponent<Breakable>()?.Damage(damage);

                // Tạo hiệu ứng tại vị trí va chạm.
                if (critical || hostile)
                    EffectPool.Shockwave(hit.point, visual.color, critical ? 1.85f : 1.15f, .2f);
                EffectPool.Burst(hit.point, visual.color, critical ? 12 : 6);

                // Đạn đã va chạm nên đưa về nhóm đạn tái sử dụng và dừng xử lý.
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
        void Release()
        {
            // Tắt viên đạn và đưa lại vào danh sách để lần sau dùng lại.
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }
        public static void ClearAll()
        {
            // Tắt toàn bộ đạn còn tồn tại khi chuyển phòng hoặc bắt đầu run mới.
            foreach (var b in FindObjectsByType<Bullet>(FindObjectsSortMode.None)) if (b.gameObject.activeSelf) b.Release();
        }
    }
}
