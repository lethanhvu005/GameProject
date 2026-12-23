using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Nhận chuột trái và tạo projectile theo Weapon hiện tại.
    /// WeaponManager chịu trách nhiệm kiểm tra magazine, reload và cooldown.
    /// </summary>
    public sealed class PlayerShooting : MonoBehaviour
    {
        WeaponManager weapons; PlayerAim aim; PlayerDash dash; float nextShot;
        void Awake() { weapons = GetComponent<WeaponManager>(); aim = GetComponent<PlayerAim>(); dash = GetComponent<PlayerDash>(); }
        void Update() { if (GameManager.Instance.IsPlaying && Input.GetMouseButton(0) && !UIManager.Instance.BlocksShooting) TryShoot(); }
        public bool TryShoot()
        {
            // Nếu không đủ điều kiện, Consume() trả false và không tạo đạn.
            // Kiểm tra thời gian bắn và số đạn.
            if (Time.time < nextShot || !weapons.Consume()) return false;
            Weapon w = weapons.Current; nextShot = Time.time + w.FireInterval / weapons.FireRateMultiplier;
            // Dash có thể cấp một phát cường hóa với damage và hiệu ứng riêng.
            // Kiểm tra đạn có được cường hóa sau Dash không.
            bool empowered = dash && dash.EmpoweredShot;
            if (empowered) dash.ConsumeEmpower();
            float critFactor = empowered ? 1.5f : 1f;
            for (int i = 0; i < w.Pellets; i++)
            {
                // Shotgun sinh nhiều pellet theo spread; Pistol/SMG chỉ sinh một projectile.
                // Shotgun bắn nhiều pellet, súng khác bắn một viên.
                float angle = w.Pellets == 1 ? 0 : Mathf.Lerp(-w.Spread, w.Spread, i / (float)(w.Pellets - 1));
                Vector2 direction = Quaternion.Euler(0, 0, angle) * aim.Direction;
                Bullet.Spawn(aim.Muzzle, direction, w.BulletSpeed, Mathf.RoundToInt(w.Damage * weapons.DamageMultiplier * critFactor), false, empowered);
            }
            // Chạy animation và hiệu ứng bắn.
            GetComponent<ActorVisual>().Attack();
            aim.Kick(empowered);
            Vector2 side = new Vector2(-aim.Direction.y, aim.Direction.x) * (aim.Direction.x < 0 ? 1 : -1);
            EffectPool.Shell((Vector2)aim.Gun.position, side - aim.Direction * .4f);
            if (empowered) EffectPool.Shockwave(aim.Muzzle, new Color(1f, .88f, .3f, .9f), 1.9f, .22f);
            EffectPool.Burst(aim.Muzzle, empowered ? new Color(1f, .9f, .3f) : new Color(1, .8f, .3f), empowered ? 12 : 6);
            AudioManager.Instance.Play("gun"); if (w.Pellets > 1 || empowered) CameraFollow.Shake(.13f);
            return true;
        }
    }
}
