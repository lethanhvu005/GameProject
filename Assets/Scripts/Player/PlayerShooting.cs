using UnityEngine;
namespace DungeonEscape
{
    /// <summary>
    /// Nhận chuột trái và tạo projectile theo Weapon hiện tại.
    /// WeaponManager chịu trách nhiệm kiểm tra magazine, reload và cooldown.
    /// </summary>
    public sealed class PlayerShooting : MonoBehaviour
    {
        WeaponManager weapons;
        PlayerAim aim;
        PlayerDash dash;
        float nextShot;

        void Awake()
        {
            weapons = GetComponent<WeaponManager>();
            aim = GetComponent<PlayerAim>();
            dash = GetComponent<PlayerDash>();
        }

        void Update()
        {
            bool gameIsPlaying = GameManager.Instance.IsPlaying;
            bool leftMouseIsHeld = Input.GetMouseButton(0);
            bool uiBlocksShooting = UIManager.Instance.BlocksShooting;

            if (gameIsPlaying && leftMouseIsHeld && !uiBlocksShooting)
            {
                TryShoot();
            }
        }
        public bool TryShoot()
        {
            // Kiểm tra thời gian chờ giữa hai lần bắn.
            if (Time.time < nextShot)
            {
                return false;
            }

            // Kiểm tra magazine và trừ một viên đạn.
            if (!weapons.Consume())
            {
                return false;
            }

            Weapon currentWeapon = weapons.Current;

            // Tính thời điểm được bắn tiếp theo.
            nextShot =
                Time.time +
                currentWeapon.FireInterval /
                weapons.FireRateMultiplier;

            // Kiểm tra phát bắn có được cường hóa sau Dash không.
            bool empowered = dash != null && dash.EmpoweredShot;

            if (empowered)
            {
                dash.ConsumeEmpower();
            }

            float damageMultiplier = empowered ? 1.5f : 1f;

            // Shotgun tạo nhiều pellet; Pistol và SMG thường tạo một viên.
            for (int i = 0; i < currentWeapon.Pellets; i++)
            {
                float angle =
                    currentWeapon.Pellets == 1
                    ? 0f
                    : Mathf.Lerp(
                        -currentWeapon.Spread,
                        currentWeapon.Spread,
                        i / (float)(currentWeapon.Pellets - 1)
                    );

                Vector2 bulletDirection =
                    Quaternion.Euler(0f, 0f, angle) *
                    aim.Direction;

                int bulletDamage = Mathf.RoundToInt(
                    currentWeapon.Damage *
                    weapons.DamageMultiplier *
                    damageMultiplier
                );

                Bullet.Spawn(
                    aim.Muzzle,
                    bulletDirection,
                    currentWeapon.BulletSpeed,
                    bulletDamage,
                    false,
                    empowered
                );
            }
            // Chạy animation và hiệu ứng bắn.
            GetComponent<ActorVisual>().Attack();
            aim.Kick(empowered);
            Vector2 side =
                new Vector2(-aim.Direction.y, aim.Direction.x) *
                (aim.Direction.x < 0 ? 1 : -1);

            EffectPool.Shell(
                (Vector2)aim.Gun.position,
                side - aim.Direction * .4f
            );

            if (empowered)
            {
                EffectPool.Shockwave(
                    aim.Muzzle,
                    new Color(1f, .88f, .3f, .9f),
                    1.9f,
                    .22f
                );
            }

            EffectPool.Burst(
                aim.Muzzle,
                empowered
                    ? new Color(1f, .9f, .3f)
                    : new Color(1f, .8f, .3f),
                empowered ? 12 : 6
            );

            AudioManager.Instance.Play("gun");

            if (currentWeapon.Pellets > 1 || empowered)
            {
                CameraFollow.Shake(.13f);
            }
            return true;
        }
    }
}
